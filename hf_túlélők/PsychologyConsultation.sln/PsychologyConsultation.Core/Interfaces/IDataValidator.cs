using PsychologyConsultation.Core.Data;

namespace PsychologyConsultation.Core.Interfaces
{
    public interface IDataValidator
    {
        void Validate(ApplicationData data);
    }
}