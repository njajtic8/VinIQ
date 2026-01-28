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
    }
}
