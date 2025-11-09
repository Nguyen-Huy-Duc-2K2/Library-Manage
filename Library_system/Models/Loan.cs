namespace Library_system.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public int PatronId { get; set; }
        public Patron? Patron { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal LateFee { get; set; }
        public Loan_Status LoanStatus { get; set; } = Loan_Status.None; // Default 
    }

    public enum Loan_Status
    {
        None,
        Active,
        Overdue,
        Invalid,
        Returned
    }
}
