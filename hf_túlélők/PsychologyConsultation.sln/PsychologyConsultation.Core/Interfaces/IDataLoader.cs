using PsychologyConsultation.Core.Data;

namespace PsychologyConsultation.Core.Interfaces
{
    public interface IDataLoader
    {
        ApplicationData Load(string filePath);
    }
}