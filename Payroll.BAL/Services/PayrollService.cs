
using Payroll.BAL.IServices;
using Payroll.DAL.Interfaces;
using Payroll.Model.Common;
using Payroll.Model.DTOs;
using System.Net;

namespace Payroll.BAL.Services
{
    public class PayrollService : IPayrollService
    {
        private readonly IPayrollRepository _payrollRepository;

        public PayrollService(IPayrollRepository payrollRepository)
        {
            _payrollRepository = payrollRepository;
        }

        public async Task<ResponseModel> RunPayrollAsync(PayrollRequestDTO request)
        {
            var response = new ResponseModel();

            try
            {
                if (request == null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = "Payroll request is required.";
                    response.Error = true;
                    return response;
                }

                if (request.Month < 1 || request.Month > 12)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = "Invalid month.";
                    response.Error = true;
                    return response;
                }

                if (request.Year < 2000 || request.Year > 2100)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = "Invalid year.";
                    response.Error = true;
                    return response;
                }

                var payrollResult = await _payrollRepository.RunPayrollAsync(request.Month, request.Year);

                response.StatusCode = HttpStatusCode.OK;
                response.Message = "Payroll processed successfully.";
                response.Data = payrollResult;
                response.DataLength = 1;
                response.TotalRecords = 1;
                response.Error = false;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = "Payroll processing failed.";
                response.Error = true;
                response.ErrorDetail = ex.Message;
            }

            return response;
        }

        public async Task<ResponseModel> GetPayrollByMonthAsync(int month, int year)
        {
            var response = new ResponseModel();

            try
            {
                if (month < 1 || month > 12 || year < 2000 || year > 2100)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = "Invalid month or year.";
                    response.Error = true;
                    return response;
                }

                var payrollDetails = await _payrollRepository.GetPayrollByMonthAsync(month, year);

                var detailsList = payrollDetails.ToList();

                response.StatusCode = HttpStatusCode.OK;
                response.Message = "Payroll details fetched successfully.";
                response.Data = detailsList;
                response.DataLength = detailsList.Count;
                response.TotalRecords = detailsList.Count;
                response.Error = false;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = "Failed to fetch payroll details.";
                response.Error = true;
                response.ErrorDetail = ex.Message;
            }

            return response;
        }

        public async Task<ResponseModel> GetPayslipAsync(int runId, int employeeId)
        {
            var response = new ResponseModel();

            try
            {
                if (runId <= 0 || employeeId <= 0)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Message = "Invalid Run ID or Employee ID.";
                    response.Error = true;
                    return response;
                }

                var payslip = await _payrollRepository.GetPayslipAsync(runId, employeeId);

                if (payslip == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Message = "Payslip not found.";
                    response.Error = true;
                    return response;
                }

                response.StatusCode = HttpStatusCode.OK;
                response.Message = "Payslip fetched successfully.";
                response.Data = payslip;
                response.DataLength = 1;
                response.TotalRecords = 1;
                response.Error = false;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Message = "Failed to fetch payslip.";
                response.Error = true;
                response.ErrorDetail = ex.Message;
            }

            return response;
        }
    }
}
