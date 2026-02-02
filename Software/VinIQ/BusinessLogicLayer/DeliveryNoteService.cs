using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class DeliveryNoteService
    {
        public List<DeliveryNote> GetDeliveryNotes()
        {
            using (var repo = new DataAccesLayer.Repositories.DeliveryNoteRepository())
            {
                return repo.GetDeliveryNotes().ToList();
            }
        }
        public DeliveryNote GetDeliveryNoteById(int deliveryNoteId)
        {
            using (var repo = new DataAccesLayer.Repositories.DeliveryNoteRepository())
            {
                return repo.GetDeliveryNoteById(deliveryNoteId);
            }
        }
        public bool RemoveDeliveryNote(DeliveryNote deliveryNote)
        {
            using (var repo = new DataAccesLayer.Repositories.DeliveryNoteRepository())
            {
                return repo.RemoveDeliveryNote(deliveryNote) > 0;
            }
        }
        public bool AddDeliveryNote(DeliveryNote deliveryNote)
        {
            using (var repo = new DataAccesLayer.Repositories.DeliveryNoteRepository())
            {
                return repo.AddDeliveryNote(deliveryNote) > 0;
            }
        }
        public bool UpdateDeliveryNote(DeliveryNote deliveryNote)
        {
            using (var repo = new DataAccesLayer.Repositories.DeliveryNoteRepository())
            {
                return repo.Update(deliveryNote, true) > 0;
            }
        }
        public List<DeliveryNote> FilterDeliveryNotes(int? orderId, string name, DateTime? date)
        {
            using (var repo = new DataAccesLayer.Repositories.DeliveryNoteRepository())
            {
                var query = repo.GetDeliveryNotes();
                if (orderId.HasValue)
                    query = query.Where(dn => dn.Order_ID == orderId.Value);
                if (!string.IsNullOrWhiteSpace(name))
                    query = query.Where(dn => dn.Name.Contains(name));
                if (date.HasValue)
                    query = query.Where(dn => dn.Date == date.Value);
                return query.ToList();
            }
        }
        public bool CreateFromOrder(int orderId, out string message)
        {
            message = "";

            using (var repo = new DataAccesLayer.Repositories.DeliveryNoteRepository())
            {
                if (repo.ExistsForOrder(orderId))
                {
                    message = "Otpremnica za odabranu narudžbu već postoji.";
                    return false;
                }

                var dn = repo.CreateForOrder(orderId, saveChanges: true);
                message = $"Otpremnica kreirana: {dn.Name}";
                return true;
            }
        }
        public List<DeliveryNoteRow> GetDeliveryNoteWithCustomers()
        {
            using (var repo = new DataAccesLayer.Repositories.DeliveryNoteRepository())
            {
                return repo.GetDeliveryNotesWithCustomer().ToList();
            }
        }
    }
}
