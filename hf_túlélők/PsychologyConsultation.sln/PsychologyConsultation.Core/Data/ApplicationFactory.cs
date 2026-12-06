using System;
using PsychologyConsultation.Core.Interfaces;

namespace PsychologyConsultation.Core.Data
{
    public class ApplicationFactory
    {
        private readonly IDataLoader _dataLoader;

        public ApplicationFactory(IDataLoader dataLoader)
        {
            _dataLoader = dataLoader;
        }

        public ApplicationContext Create(
            string filePath,
            TimeProvider? clock = null)
        {
            ApplicationData data =
                _dataLoader.Load(filePath);

            return new ApplicationContext(data, clock);
        }
    }
}