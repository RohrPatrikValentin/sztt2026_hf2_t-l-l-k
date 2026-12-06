using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PsychologyConsultation.Core.Exceptions;

namespace PsychologyConsultation.Tests.TestHelpers
{
    public static class TestAssert
    {
        public static void ThrowsBusinessException(Action action)
        {
            Assert.ThrowsExactly<BusinessException>(action);
        }

        public static void ThrowsDataLoadException(Action action)
        {
            Assert.ThrowsExactly<DataLoadException>(action);
        }
    }
}