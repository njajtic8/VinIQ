using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class DeliveryNoteRepository : Repository<DeliveryNote>
    {
        public DeliveryNoteRepository() : base(new Database()){ }

        public IQueryable<DeliveryNote> GetDeliveryNotes()
        {
            using (var context = new Database())
            {
                var sql = from dn in context.DeliveryNotes
                          select dn;
                return sql;
            }
        }
        public DeliveryNote GetDeliveryNoteById(int deliveryNoteId)
        {
            using (var context = new Database())
            {
                var sql = from dn in context.DeliveryNotes
                          where dn.Id_DeliveryNote == deliveryNoteId
                          select dn;
                return sql.FirstOrDefault();
            }
        }
        public int RemoveDeliveryNote(DeliveryNote deliveryNote, bool saveChanges = true)
        {
            using (var context = new Database())
            {
                var item = context.DeliveryNotes.FirstOrDefault(dn => dn.Id_DeliveryNote == deliveryNote.Id_DeliveryNote);
                if (item == null) return 0;
                context.DeliveryNotes.Remove(item);
                if (saveChanges)
                    return context.SaveChanges();
                return 1;
            }
        }
        public int AddDeliveryNote(DeliveryNote deliveryNote, bool saveChanges = true)
        {
            using (var context = new Database())
            {
                context.DeliveryNotes.Add(deliveryNote);
                if (saveChanges)
                    return context.SaveChanges();
                return 1;
            }
        }
        public override int Update(DeliveryNote entity, bool saveChanges = true)
        {
            using (var context = new Database())
            {
                var sql = from dn in context.DeliveryNotes
                          where dn.Id_DeliveryNote == entity.Id_DeliveryNote
                          select dn;
                var item = sql.FirstOrDefault();
                if (item == null) return 0;
                item.Name = entity.Name;
                item.Date = entity.Date;
                item.Order_ID = entity.Order_ID;
                if (saveChanges)
                    return context.SaveChanges();
                return 1;
            }
        }
        public IQueryable<DeliveryNote> FilterDeliveryNotes(int ? orderId, string name, DateTime? date)
        {
            using (var context = new Database())
            {
                var sql = from dn in context.DeliveryNotes
                          select dn;
                if (orderId.HasValue)
                    sql = sql.Where(dn => dn.Order_ID == orderId.Value);
                if (!string.IsNullOrWhiteSpace(name))
                    sql = sql.Where(dn => dn.Name.Contains(name));
                if (date.HasValue)
                    sql = sql.Where(dn => dn.Date == date.Value);
                return sql;
            }
        }


    }
}
