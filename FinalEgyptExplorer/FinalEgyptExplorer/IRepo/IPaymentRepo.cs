using FinalEgyptExplorer.Entities;
using System.Collections.Generic;

namespace FinalEgyptExplorer.IRepo
{
    public interface IPaymentRepo
    {
        void Add(Payment p);
        void Update(Payment p);
        Payment GetById(int id);
        List<Payment> GetAll();
        void Save();
    }
}
