namespace Stationnement.Core.Interfaces;

public interface IHorloge
{
    DateTime Maintenant();
}

public sealed class HorlogeSysteme : IHorloge
{
    public DateTime Maintenant() => DateTime.Now;
}
