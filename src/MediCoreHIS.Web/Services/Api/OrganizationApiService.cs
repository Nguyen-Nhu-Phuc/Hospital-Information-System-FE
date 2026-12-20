using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using MediCoreHIS.Web.Models;

namespace MediCoreHIS.Web.Services.Api
{
    public sealed class OrganizationApiService
    {
        private readonly ApiClient _client = new ApiClient();

        public Task<ApiResult<PagedResult<DepartmentDto>>> GetDepartmentsAsync(int page = 1, int size = 20, string search = null) =>
            _client.GetAsync<PagedResult<DepartmentDto>>(BuildQuery("departments", page, size, search));

        public Task<ApiResult<DepartmentDto>> CreateDepartmentAsync(string code, string name, bool isActive = true) =>
            _client.PostAsync<DepartmentDto>("departments", new { code, name, isActive });

        public Task<ApiResult<DepartmentDto>> UpdateDepartmentAsync(Guid id, string code, string name, bool isActive) =>
            _client.PutAsync<DepartmentDto>($"departments/{id}", new { code, name, isActive });

        public Task<ApiResult<PagedResult<EmployeeDto>>> GetEmployeesAsync(int page = 1, int size = 20, string search = null) =>
            _client.GetAsync<PagedResult<EmployeeDto>>(BuildQuery("employees", page, size, search));

        public Task<ApiResult<EmployeeDto>> CreateEmployeeAsync(Guid departmentId, string code, string fullName, Guid? userId) =>
            _client.PostAsync<EmployeeDto>("employees", new { departmentId, code, fullName, userId });

        public Task<ApiResult<EmployeeDto>> UpdateEmployeeAsync(Guid id, Guid departmentId, string code, string fullName, Guid? userId, bool isActive) =>
            _client.PutAsync<EmployeeDto>($"employees/{id}", new { departmentId, code, fullName, userId, isActive });

        public Task<ApiResult<PagedResult<DoctorDto>>> GetDoctorsAsync(int page = 1, int size = 20, string search = null) =>
            _client.GetAsync<PagedResult<DoctorDto>>(BuildQuery("doctors", page, size, search));

        public Task<ApiResult<DoctorDto>> CreateDoctorAsync(Guid employeeId, string licenseNumber, string specialty) =>
            _client.PostAsync<DoctorDto>("doctors", new { employeeId, licenseNumber, specialty });

        public Task<ApiResult<DoctorDto>> UpdateDoctorAsync(Guid id, Guid employeeId, string licenseNumber, string specialty) =>
            _client.PutAsync<DoctorDto>($"doctors/{id}", new { employeeId, licenseNumber, specialty });

        public Task<ApiResult<PagedResult<ServiceDto>>> GetServicesAsync(int page = 1, int size = 20, string search = null) =>
            _client.GetAsync<PagedResult<ServiceDto>>(BuildQuery("services", page, size, search));

        public Task<ApiResult<ServiceDto>> CreateServiceAsync(string code, string name) =>
            _client.PostAsync<ServiceDto>("services", new { code, name });

        public Task<ApiResult<ServiceDto>> UpdateServiceAsync(Guid id, string code, string name, bool isActive) =>
            _client.PutAsync<ServiceDto>($"services/{id}", new { code, name, isActive });

        public Task<ApiResult<List<PriceDto>>> GetServicePricesAsync(Guid serviceId) =>
            _client.GetAsync<List<PriceDto>>($"services/{serviceId}/prices");

        public Task<ApiResult<PriceDto>> AddServicePriceAsync(Guid serviceId, decimal amount, DateTimeOffset effectiveFrom, DateTimeOffset? effectiveTo) =>
            _client.PostAsync<PriceDto>($"services/{serviceId}/prices", new { amount, effectiveFrom, effectiveTo });

        private static string BuildQuery(string path, int page, int size, string search)
        {
            var url = $"{path}?page={page}&size={size}";
            if (!string.IsNullOrWhiteSpace(search))
            {
                url += "&search=" + HttpUtility.UrlEncode(search.Trim());
            }
            return url;
        }
    }
}
