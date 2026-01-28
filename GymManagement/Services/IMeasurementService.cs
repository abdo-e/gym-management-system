using System.Collections.Generic;
using System;
using GymManagement.Models;

namespace GymManagement.Services
{
    public interface IMeasurementService
    {
        IEnumerable<MemberMeasurement> GetForMember(int memberId);
        MemberMeasurement? GetById(int id);
        void Add(MemberMeasurement measurement);
        void Update(MemberMeasurement measurement);
        void Delete(int id);
        
        // Analytical helpers
        IEnumerable<MemberMeasurement> GetLatestMeasurements(int memberId, int count = 10);
        MemberMeasurement? GetPreviousMeasurement(int memberId, DateTime currentMeasurementDate);
    }
}
