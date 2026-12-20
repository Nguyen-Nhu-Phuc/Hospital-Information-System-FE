using System;
using System.Collections.Generic;
using System.Linq;
using MediCoreHIS.Web.Services.Authentication;

namespace MediCoreHIS.Web.Services.Authorization
{
    /// <summary>
    /// UI-side permission matrix mirrored from backend IdentitySeed.cs.
    /// Used purely to tailor navigation and action visibility; backend always enforces authoritative authorization.
    /// </summary>
    public static class PermissionService
    {
        private static readonly Dictionary<string, string[]> Matrix = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["identity.manage"] = new[] { "SuperAdmin" },
            ["organization.read"] = new[] { "SuperAdmin", "HospitalManager", "Receptionist", "Doctor", "Nurse", "Accountant" },
            ["organization.write"] = new[] { "SuperAdmin", "HospitalManager" },
            ["patients.read"] = new[] { "SuperAdmin", "HospitalManager", "Receptionist", "Doctor", "Nurse" },
            ["patients.write"] = new[] { "SuperAdmin", "Receptionist" },
            ["appointments.read"] = new[] { "SuperAdmin", "HospitalManager", "Receptionist", "Doctor" },
            ["appointments.write"] = new[] { "SuperAdmin", "Receptionist" },
            ["encounters.read"] = new[] { "SuperAdmin", "Receptionist", "Doctor", "Nurse" },
            ["encounters.write"] = new[] { "SuperAdmin", "Receptionist" },
            ["encounters.transition"] = new[] { "SuperAdmin", "Doctor" },
            ["queue.read"] = new[] { "SuperAdmin", "Receptionist", "Doctor", "Nurse" },
            ["clinical.read"] = new[] { "Doctor", "Nurse", "SuperAdmin" },
            ["clinical.vitals.write"] = new[] { "Doctor", "Nurse" },
            ["clinical.records.write"] = new[] { "Doctor" },
            ["clinical.sign"] = new[] { "Doctor" },
            ["pharmacy.read"] = new[] { "SuperAdmin", "Doctor", "Pharmacist", "HospitalManager" },
            ["pharmacy.catalog.write"] = new[] { "SuperAdmin", "Pharmacist" },
            ["pharmacy.stock.write"] = new[] { "SuperAdmin", "Pharmacist" },
            ["pharmacy.prescribe"] = new[] { "Doctor" },
            ["pharmacy.dispense"] = new[] { "Pharmacist" },
            ["billing.read"] = new[] { "SuperAdmin", "Accountant", "HospitalManager" },
            ["billing.write"] = new[] { "SuperAdmin", "Accountant" },
            ["reports.read"] = new[] { "SuperAdmin", "HospitalManager" },
            ["reports.export"] = new[] { "SuperAdmin", "HospitalManager" },
            ["helpdesk.read"] = new[] { "SuperAdmin", "ITSupport", "HospitalManager", "Receptionist", "Doctor", "Nurse", "LabTechnician", "Radiologist", "Pharmacist", "Accountant" },
            ["helpdesk.create"] = new[] { "SuperAdmin", "ITSupport", "HospitalManager", "Receptionist", "Doctor", "Nurse", "LabTechnician", "Radiologist", "Pharmacist", "Accountant" },
            ["helpdesk.manage"] = new[] { "ITSupport", "SuperAdmin" },
            ["audit.read"] = new[] { "SuperAdmin" },
            ["lab.read"] = new[] { "SuperAdmin", "Doctor", "LabTechnician" },
            ["lab.catalog.write"] = new[] { "SuperAdmin" },
            ["lab.order"] = new[] { "Doctor" },
            ["lab.process"] = new[] { "LabTechnician" },
            ["lab.verify"] = new[] { "LabTechnician" },
            ["radiology.read"] = new[] { "SuperAdmin", "Doctor", "Radiologist" },
            ["radiology.catalog.write"] = new[] { "SuperAdmin" },
            ["radiology.order"] = new[] { "Doctor" },
            ["radiology.process"] = new[] { "Radiologist" },
            ["radiology.verify"] = new[] { "Radiologist" },
            ["notifications.read"] = new[] { "SuperAdmin", "Receptionist", "Doctor", "Nurse", "LabTechnician", "Radiologist", "Pharmacist", "Accountant", "HospitalManager", "ITSupport" }
        };

        public static bool HasPermission(string permissionCode)
        {
            if (string.IsNullOrWhiteSpace(permissionCode)) return true;
            var userRoles = SessionAuthStore.Roles;
            if (userRoles == null || userRoles.Count == 0) return false;
            string[] allowed;
            if (!Matrix.TryGetValue(permissionCode, out allowed)) return false;
            return userRoles.Any(r => allowed.Contains(r, StringComparer.OrdinalIgnoreCase));
        }

        public static bool HasAnyPermission(params string[] permissionCodes)
        {
            if (permissionCodes == null || permissionCodes.Length == 0) return true;
            return permissionCodes.Any(HasPermission);
        }

        public static bool IsInRole(string roleName)
        {
            return SessionAuthStore.Roles.Any(r => string.Equals(r, roleName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
