using Calculadora.Services;

namespace CalculadoraTestes;

public class CalculadoraTestes
{
    private CalculadoraImp _calc;

    public CalculadoraTestes()
    {
        _calc = new CalculadoraImp();
    }

    [Fact]
    public void DeveSomar5Com5ERetornar10()
    {
        //Arrange
        int x = 5;
        int y = 5;

        //Act
        int resultado = _calc.Somar(x, y);

        //Assert
        Assert.Equal(10, resultado);
    }
}
