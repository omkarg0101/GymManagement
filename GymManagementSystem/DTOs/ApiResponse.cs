using NPOI.SS.Formula.Functions;

namespace GymManagementSystem.DTOs
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }
}
