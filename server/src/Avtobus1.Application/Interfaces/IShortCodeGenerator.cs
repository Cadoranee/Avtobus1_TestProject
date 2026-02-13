namespace Avtobus1.Application.Interfaces;

public interface IShortCodeGenerator
{
    string Generate(int length = 8);
}
