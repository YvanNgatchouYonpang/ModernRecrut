
using Xunit;
using Moq;
using AutoFixture;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ModernRecrut.MVC.Controllers;
using ModernRecrut.MVC.Interfaces;
using ModernRecrut.MVC.Models;
using System.Security.Claims;

namespace ModernRecrut.MVC.UnitTests
{
    public class PostulationControllerTests
    {
        private readonly Mock<IConsultationDocumentsService>
            _consultationDocumentsServiceMock;

        private readonly Mock<IPostulationService>
            _postulationServiceMock;

        private readonly Mock<IEmploisService>
            _emploisServiceMock;

        private readonly PostulationController _controller;

        private readonly Fixture _fixture;

        private readonly string _idCandidat = "candidat-test";

        public PostulationControllerTests()
        {
            // Initialisation des simulacres
            _consultationDocumentsServiceMock =
                new Mock<IConsultationDocumentsService>();

            _postulationServiceMock =
                new Mock<IPostulationService>();

            _emploisServiceMock =
                new Mock<IEmploisService>();

            _fixture = new Fixture();

            // Initialisation du contrôleur
            _controller = new PostulationController(
                _consultationDocumentsServiceMock.Object,
                _postulationServiceMock.Object,
                _emploisServiceMock.Object);

            // Simulation du candidat connecté
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, _idCandidat),
                new Claim(ClaimTypes.Role, "Candidat")
            };

            var identity = new ClaimsIdentity(claims, "Test");

            var user = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = user
                }
            };

            // Par défaut, le candidat possède les deux documents
            _consultationDocumentsServiceMock
                .Setup(s => s.PossedeDocumentAsync(_idCandidat, "CV"))
                .ReturnsAsync(true);

            _consultationDocumentsServiceMock
                .Setup(s => s.PossedeDocumentAsync(
                    _idCandidat, "Lettre de motivation"))
                .ReturnsAsync(true);
        }

        // Création d'une postulation valide pour les tests
        private Postulation CreerPostulationValide()
        {
            var postulation = _fixture.Create<Postulation>();

            postulation.IdCandidat = _idCandidat;
            postulation.OffreDEmploiID = 1;
            postulation.PretentionSalariale = 60000;
            postulation.DateDisponibilite = DateTime.Today.AddDays(15);

            return postulation;
        }

        // Simulation d'une postulation existante
        private void ConfigurerPostulationExistante(
            Postulation postulation)
        {
            _postulationServiceMock
                .Setup(s => s.ObtenirSelonIdAsync(postulation.Id))
                .ReturnsAsync(postulation);
        }

        // Simulation d'une offre d'emploi existante
        private void ConfigurerOffreExistante()
        {
            var emploi = new Emplois
            {
                Id = 1
            };

            var emplois = new List<Emplois>
            {
                emploi
            };

            _emploisServiceMock
                .Setup(s => s.ObtenirTout())
                .ReturnsAsync(emplois);
        }


        // ============================================
        // TESTS HTTP POST POSTULER
        // ============================================

        [Fact]
        public async Task Postuler_CandidatSansIdentifiant_Retourne_ChallengeResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            _controller.ControllerContext.HttpContext.User =
                new ClaimsPrincipal(new ClaimsIdentity());

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<ChallengeResult>();
        }

        [Fact]
        public async Task Postuler_CVAbsent_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            _consultationDocumentsServiceMock
                .Setup(s => s.PossedeDocumentAsync(_idCandidat, "CV"))
                .ReturnsAsync(false);

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[string.Empty]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    "Un CV est obligatoire pour postuler. Veuillez déposer au préalable un CV dans votre espace Documents");

            _postulationServiceMock.Verify(
                s => s.AjouterAsync(It.IsAny<Postulation>()),
                Times.Never());
        }

        [Fact]
        public async Task Postuler_LettreMotivationAbsente_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            _consultationDocumentsServiceMock
                .Setup(s => s.PossedeDocumentAsync(
                    _idCandidat, "Lettre de motivation"))
                .ReturnsAsync(false);

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[string.Empty]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    "Une lettre de motivation est obligatoire pour postuler. Veuillez déposer au préalable une lettre de motivation dans votre espace Documents");

            _postulationServiceMock.Verify(
                s => s.AjouterAsync(It.IsAny<Postulation>()),
                Times.Never());
        }

        [Fact]
        public async Task Postuler_DateAnterieure_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.DateDisponibilite =
                DateTime.Today.AddDays(-1);

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[
                nameof(Postulation.DateDisponibilite)]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    $"La date de disponibilité doit être supérieure à la date du jour et inférieure au {DateTime.Today.AddDays(45):dd/MM/yyyy}");
        }

        [Fact]
        public async Task Postuler_DateEgaleAujourdhui_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.DateDisponibilite = DateTime.Today;

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState.ContainsKey(
                nameof(Postulation.DateDisponibilite))
                .Should().BeTrue();
        }

        [Fact]
        public async Task Postuler_DateSuperieureA45Jours_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.DateDisponibilite =
                DateTime.Today.AddDays(46);

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[
                nameof(Postulation.DateDisponibilite)]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    $"La date de disponibilité doit être supérieure à la date du jour et inférieure au {DateTime.Today.AddDays(45):dd/MM/yyyy}");
        }

        [Fact]
        public async Task Postuler_SalaireSuperieurA150000_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.PretentionSalariale = 150001;

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[
                nameof(Postulation.PretentionSalariale)]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    "Votre présentation salariale est au-delà de nos limites");
        }

        [Fact]
        public async Task Postuler_OffreInexistante_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            var emplois = new List<Emplois>
            {
                new Emplois { Id = 2 }
            };

            _emploisServiceMock
                .Setup(s => s.ObtenirTout())
                .ReturnsAsync(emplois);

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState[string.Empty]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    "L'offre d'emploi sélectionnée n'existe pas.");

            _postulationServiceMock.Verify(
                s => s.AjouterAsync(It.IsAny<Postulation>()),
                Times.Never());
        }

        [Fact]
        public async Task Postuler_DonneesValides_Retourne_RedirectToActionResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.IdCandidat = "autre-candidat";

            ConfigurerOffreExistante();

            _postulationServiceMock
                .Setup(s => s.AjouterAsync(It.IsAny<Postulation>()))
                .Returns(Task.CompletedTask);

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<RedirectToActionResult>();

            var redirection = (RedirectToActionResult)resultat;

            redirection.ActionName.Should().Be("Index");

            postulation.IdCandidat.Should().Be(_idCandidat);

            _postulationServiceMock.Verify(
                s => s.AjouterAsync(postulation),
                Times.Once());
        }

        [Fact]
        public async Task Postuler_Date45JoursEtSalaire150000_Retourne_RedirectToActionResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.DateDisponibilite =
                DateTime.Today.AddDays(45);

            postulation.PretentionSalariale = 150000;

            ConfigurerOffreExistante();

            _postulationServiceMock
                .Setup(s => s.AjouterAsync(It.IsAny<Postulation>()))
                .Returns(Task.CompletedTask);

            // Lorsque
            var resultat = await _controller.Postuler(postulation);

            // Alors
            resultat.Should().BeOfType<RedirectToActionResult>();

            var redirection = (RedirectToActionResult)resultat;

            redirection.ActionName.Should().Be("Index");

            _controller.ModelState.IsValid.Should().BeTrue();

            _postulationServiceMock.Verify(
                s => s.AjouterAsync(postulation),
                Times.Once());
        }


        // ============================================
        // TESTS HTTP GET MODIFIER
        // ============================================

        [Fact]
        public async Task ModifierGet_CandidatSansIdentifiant_Retourne_ChallengeResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            _controller.ControllerContext.HttpContext.User =
                new ClaimsPrincipal(new ClaimsIdentity());

            // Lorsque
            var resultat = await _controller.Modifier(postulation.Id);

            // Alors
            resultat.Should().BeOfType<ChallengeResult>();
        }

        [Fact]
        public async Task ModifierGet_PostulationInexistante_Retourne_NotFoundResult()
        {
            // Étant donné
            var id = "postulation-inexistante";

            _postulationServiceMock
                .Setup(s => s.ObtenirSelonIdAsync(id))
                .ReturnsAsync((Postulation?)null);

            // Lorsque
            var resultat = await _controller.Modifier(id);

            // Alors
            resultat.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task ModifierGet_AutreCandidat_Retourne_ForbidResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.IdCandidat = "autre-candidat";

            ConfigurerPostulationExistante(postulation);

            // Lorsque
            var resultat = await _controller.Modifier(postulation.Id);

            // Alors
            resultat.Should().BeOfType<ForbidResult>();
        }

        [Fact]
        public async Task ModifierGet_DateMoins5Jours_Retourne_ForbidResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.DateDisponibilite =
                DateTime.Today.AddDays(-5);

            ConfigurerPostulationExistante(postulation);

            // Lorsque
            var resultat = await _controller.Modifier(postulation.Id);

            // Alors
            resultat.Should().BeOfType<ForbidResult>();
        }

        [Fact]
        public async Task ModifierGet_DatePlus5Jours_Retourne_ForbidResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.DateDisponibilite =
                DateTime.Today.AddDays(5);

            ConfigurerPostulationExistante(postulation);

            // Lorsque
            var resultat = await _controller.Modifier(postulation.Id);

            // Alors
            resultat.Should().BeOfType<ForbidResult>();
        }

        [Fact]
        public async Task ModifierGet_DateMoins6Jours_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.DateDisponibilite =
                DateTime.Today.AddDays(-6);

            ConfigurerPostulationExistante(postulation);

            // Lorsque
            var resultat = await _controller.Modifier(postulation.Id);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            var vue = (ViewResult)resultat;

            vue.Model.Should().BeSameAs(postulation);
        }

        [Fact]
        public async Task ModifierGet_DatePlus6Jours_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            postulation.DateDisponibilite =
                DateTime.Today.AddDays(6);

            ConfigurerPostulationExistante(postulation);

            // Lorsque
            var resultat = await _controller.Modifier(postulation.Id);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            var vue = (ViewResult)resultat;

            vue.Model.Should().BeSameAs(postulation);
        }


        // ============================================
        // TESTS HTTP POST MODIFIER
        // ============================================

        [Fact]
        public async Task ModifierPost_CandidatSansIdentifiant_Retourne_ChallengeResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            _controller.ControllerContext.HttpContext.User =
                new ClaimsPrincipal(new ClaimsIdentity());

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<ChallengeResult>();
        }

        [Fact]
        public async Task ModifierPost_PostulationInexistante_Retourne_NotFoundResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            _postulationServiceMock
                .Setup(s => s.ObtenirSelonIdAsync(postulation.Id))
                .ReturnsAsync((Postulation?)null);

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task ModifierPost_AutreCandidat_Retourne_ForbidResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            var postulationExistante = CreerPostulationValide();

            postulationExistante.Id = postulation.Id;
            postulationExistante.IdCandidat = "autre-candidat";

            ConfigurerPostulationExistante(postulationExistante);

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<ForbidResult>();

            _postulationServiceMock.Verify(
                s => s.ModifierAsync(It.IsAny<Postulation>()),
                Times.Never());
        }

        [Fact]
        public async Task ModifierPost_DateExistanteMoins5Jours_Retourne_ForbidResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            var postulationExistante = CreerPostulationValide();

            postulationExistante.Id = postulation.Id;

            postulationExistante.DateDisponibilite =
                DateTime.Today.AddDays(-5);

            ConfigurerPostulationExistante(postulationExistante);

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<ForbidResult>();

            _postulationServiceMock.Verify(
                s => s.ModifierAsync(It.IsAny<Postulation>()),
                Times.Never());
        }

        [Fact]
        public async Task ModifierPost_DateExistantePlus5Jours_Retourne_ForbidResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            var postulationExistante = CreerPostulationValide();

            postulationExistante.Id = postulation.Id;

            postulationExistante.DateDisponibilite =
                DateTime.Today.AddDays(5);

            ConfigurerPostulationExistante(postulationExistante);

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<ForbidResult>();

            _postulationServiceMock.Verify(
                s => s.ModifierAsync(It.IsAny<Postulation>()),
                Times.Never());
        }

        [Fact]
        public async Task ModifierPost_CVAbsent_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            ConfigurerPostulationExistante(postulation);

            _consultationDocumentsServiceMock
                .Setup(s => s.PossedeDocumentAsync(_idCandidat, "CV"))
                .ReturnsAsync(false);

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[string.Empty]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    "Un CV est obligatoire pour postuler. Veuillez déposer au préalable un CV dans votre espace Documents");

            _postulationServiceMock.Verify(
                s => s.ModifierAsync(It.IsAny<Postulation>()),
                Times.Never());
        }

        [Fact]
        public async Task ModifierPost_LettreMotivationAbsente_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            ConfigurerPostulationExistante(postulation);

            _consultationDocumentsServiceMock
                .Setup(s => s.PossedeDocumentAsync(
                    _idCandidat, "Lettre de motivation"))
                .ReturnsAsync(false);

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[string.Empty]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    "Une lettre de motivation est obligatoire pour postuler. Veuillez déposer au préalable une lettre de motivation dans votre espace Documents");

            _postulationServiceMock.Verify(
                s => s.ModifierAsync(It.IsAny<Postulation>()),
                Times.Never());
        }

        [Fact]
        public async Task ModifierPost_DateEgaleAujourdhui_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            var postulationExistante = CreerPostulationValide();

            postulationExistante.Id = postulation.Id;

            ConfigurerPostulationExistante(postulationExistante);

            postulation.DateDisponibilite = DateTime.Today;

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[
                nameof(Postulation.DateDisponibilite)]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    $"La date de disponibilité doit être supérieure à la date du jour et inférieure au {DateTime.Today.AddDays(45):dd/MM/yyyy}");
        }

        [Fact]
        public async Task ModifierPost_DateSuperieureA45Jours_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            var postulationExistante = CreerPostulationValide();

            postulationExistante.Id = postulation.Id;

            ConfigurerPostulationExistante(postulationExistante);

            postulation.DateDisponibilite =
                DateTime.Today.AddDays(46);

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[
                nameof(Postulation.DateDisponibilite)]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    $"La date de disponibilité doit être supérieure à la date du jour et inférieure au {DateTime.Today.AddDays(45):dd/MM/yyyy}");
        }

        [Fact]
        public async Task ModifierPost_SalaireSuperieurA150000_Retourne_ViewResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            ConfigurerPostulationExistante(postulation);

            postulation.PretentionSalariale = 150001;

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<ViewResult>();

            _controller.ModelState.IsValid.Should().BeFalse();

            _controller.ModelState[
                nameof(Postulation.PretentionSalariale)]!.Errors
                .Should().Contain(e => e.ErrorMessage ==
                    "Votre présentation salariale est au-delà de nos limites");
        }

        [Fact]
        public async Task ModifierPost_DonneesValides_Retourne_RedirectToActionResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            var postulationExistante = CreerPostulationValide();

            postulationExistante.Id = postulation.Id;

            ConfigurerPostulationExistante(postulationExistante);

            postulation.IdCandidat = "autre-candidat";
            postulation.OffreDEmploiID = 99;
            postulation.PretentionSalariale = 75000;

            _postulationServiceMock
                .Setup(s => s.ModifierAsync(It.IsAny<Postulation>()))
                .Returns(Task.CompletedTask);

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<RedirectToActionResult>();

            var redirection = (RedirectToActionResult)resultat;

            redirection.ActionName.Should().Be("Index");

            postulation.IdCandidat.Should().Be(_idCandidat);

            postulation.OffreDEmploiID.Should().Be(
                postulationExistante.OffreDEmploiID);

            postulation.PretentionSalariale.Should().Be(75000);

            _postulationServiceMock.Verify(
                s => s.ModifierAsync(postulation),
                Times.Once());
        }

        [Fact]
        public async Task ModifierPost_DateExistanteMoins6JoursEtDonneesLimites_Retourne_RedirectToActionResult()
        {
            // Étant donné
            var postulation = CreerPostulationValide();

            var postulationExistante = CreerPostulationValide();

            postulationExistante.Id = postulation.Id;

            postulationExistante.DateDisponibilite =
                DateTime.Today.AddDays(-6);

            ConfigurerPostulationExistante(postulationExistante);

            postulation.DateDisponibilite =
                DateTime.Today.AddDays(45);

            postulation.PretentionSalariale = 150000;

            _postulationServiceMock
                .Setup(s => s.ModifierAsync(It.IsAny<Postulation>()))
                .Returns(Task.CompletedTask);

            // Lorsque
            var resultat = await _controller.Modifier(postulation);

            // Alors
            resultat.Should().BeOfType<RedirectToActionResult>();

            var redirection = (RedirectToActionResult)resultat;

            redirection.ActionName.Should().Be("Index");

            _controller.ModelState.IsValid.Should().BeTrue();

            _postulationServiceMock.Verify(
                s => s.ModifierAsync(postulation),
                Times.Once());
        }
    }
}
