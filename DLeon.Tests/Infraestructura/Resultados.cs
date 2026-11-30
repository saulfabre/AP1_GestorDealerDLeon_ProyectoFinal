using Aplicada1.Core;

namespace DLeon.Tests.Infraestructura;

/// <summary>
/// Varios servicios devuelven Result.Success(false) cuando no guardaron ni eliminaron nada,
/// así que IsSuccess solo no basta: también hay que mirar el valor.
/// </summary>
public static class Resultados
{
    public static bool Completado(Result resultado) =>
        resultado.IsSuccess && resultado is not Result<bool> { Value: false };

    public static void AssertCompletado(Result resultado) =>
        Assert.True(Completado(resultado),
            resultado.IsSuccess ? "La operación no afectó ningún registro." : resultado.Error.Description);

    public static void AssertNoCompletado(Result resultado) =>
        Assert.False(Completado(resultado), "Se esperaba que la operación no se completara.");
}
