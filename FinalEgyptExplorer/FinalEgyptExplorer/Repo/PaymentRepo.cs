using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace FinalEgyptExplorer.Repo
{
    public class PaymentRepo : IPaymentRepo
    {
        private readonly AppDbContext _context;

        public PaymentRepo(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Payment p)
        {
            _context.Payments.Add(p);
            _context.SaveChanges();
        }

        public void Update(Payment p)
        {
            _context.Payments.Update(p);
            _context.SaveChanges();
        }

        public Payment GetById(int id)
        {
            return _context.Payments
                           .Include(p => p.Booking) 
                           .FirstOrDefault(p => p.Id == id);
        }

        public List<Payment> GetAll()
        {
            return _context.Payments
                           .Include(p => p.Booking)
                           .ToList();
        }

        public void Save() {
            _context.SaveChanges();
        }
    }
}
