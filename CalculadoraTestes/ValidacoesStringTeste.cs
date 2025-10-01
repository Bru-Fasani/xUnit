using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Calculadora.Services;

namespace CalculadoraTestes
{
    public class ValidacoesStringTeste
    {
        private ValidacoesString _Vali;

        public ValidacoesStringTeste()
        {
            _Vali = new ValidacoesString();
        }

        [Fact]
        public void DeveContar3CaracteresEmOlaERetornar3()
        {
            //Arrange
            string texto = "Ola";

            //Act
            int resultado = _Vali.ContagemDeCaracteres(texto);

            //Assert
            Assert.Equal(3, resultado);  
        }
    }
}