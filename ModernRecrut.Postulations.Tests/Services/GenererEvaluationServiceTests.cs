using ModernRecrut.Postulations.API.Interfaces;
using ModernRecrut.Postulations.API.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModernRecrut.Postulations.Tests.Services
{
    public class GenererEvaluationServiceTests
    {
        private readonly GenererEvaluationService _service = new();

        [Theory]
        [InlineData(10000, "Salaire inférieur à la norme")]
        [InlineData(20000, "Salaire proche mais inférieur à la norme")]
        [InlineData(39999, "Salaire proche mais inférieur à la norme")]
        [InlineData(40000, "Salaire dans la norme")]
        [InlineData(79999, "Salaire dans la norme")]
        [InlineData(80000, "Salaire proche mais supérieur à la norme")]
        [InlineData(99999, "Salaire proche mais supérieur à la norme")]
        [InlineData(100000, "Salaire supérieur à la norme")]
        public void GenererEvaluation_DoitRetournerLaBonneNote(
            decimal salaire,
            string resultatAttendu)
        {
            // Act
            var resultat = _service.GenererEvaluation(salaire);

            // Assert
            Assert.Equal(resultatAttendu, resultat.NoteTexte);
            Assert.Equal("ApplicationPostulation", resultat.NomEmeteur);
        }
    }
}
