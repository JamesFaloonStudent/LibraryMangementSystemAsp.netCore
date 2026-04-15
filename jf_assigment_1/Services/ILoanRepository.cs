namespace jf_assigment_1.Services
{
    public interface ILoanRepository
    {

        public Task<IEnumerable<Loan>> GetAll();

        public Task<IEnumerable<Loan>> GetLoggedInUserLoans(int userId);

        public Task ReturnDevice(int id, int userId);

        public Task CheckoutDevice(int equipmentId, int userId);


    }
}
