using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Services
{
    public class LoanService
    {
        private readonly ILoanRepository _loanRepo;
        private readonly IBookRepository _bookRepo;

        public LoanService(ILoanRepository loanRepo, IBookRepository bookRepo)
        {
            _loanRepo = loanRepo;
            _bookRepo = bookRepo;
        }

        public async Task IssueBookAsync(CreateLoanDto dto)
        {
            var book = await _bookRepo.GetByIdAsync(dto.BookId);
            if (book == null || book.AvailableCopies <= 0)
                throw new Exception("Book not available");

            book.AvailableCopies--;

            var loan = new Loan
            {
                BookId = dto.BookId,
                MemberId = dto.MemberId,
                DueDate = dto.DueDate,
                Status = LoanStatus.Issued
            };

            await _loanRepo.AddAsync(loan);
            await _bookRepo.UpdateAsync(book);
        }

        public async Task ReturnBookAsync(int loanId)
        {
            var loan = await _loanRepo.GetByIdAsync(loanId);
            if (loan == null || loan.Status != LoanStatus.Issued)
                throw new Exception("Invalid loan");

            loan.Status = LoanStatus.Returned;
            loan.ReturnDate = DateTime.UtcNow;

            loan.Book.AvailableCopies++;

            await _bookRepo.UpdateAsync(loan.Book);
        }
    }
}
