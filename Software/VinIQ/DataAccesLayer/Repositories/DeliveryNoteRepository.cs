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
            var sql = from dn in Entities 
                      select dn;
            return sql;
        }
        public DeliveryNote GetDeliveryNoteById(int deliveryNoteId)
        {
            var sql = from dn in Entities
                      where dn.Id_DeliveryNote == deliveryNoteId
                      select dn;
            return sql.FirstOrDefault();
        }
        public int RemoveDeliveryNote(DeliveryNote deliveryNote, bool saveChanges = true)
        {
            var item = Entities.FirstOrDefault(dn => dn.Id_DeliveryNote == deliveryNote.Id_DeliveryNote);
            if (item == null) return 0;
            Entities.Remove(item);
            if (saveChanges)
                return Context.SaveChanges();
            return 1;
        }
        public int AddDeliveryNote(DeliveryNote deliveryNote, bool saveChanges = true)
        {
            Entities.Add(deliveryNote);
            if (saveChanges)
                return Context.SaveChanges();
            return 1;
        }
        public override int Update(DeliveryNote entity, bool saveChanges = true)
        {
            var sql = from dn in Entities
                      where dn.Id_DeliveryNote == entity.Id_DeliveryNote
                      select dn;
            var item = sql.FirstOrDefault();
            if (item == null) return 0;
            item.Name = entity.Name;
            item.Date = entity.Date;
            item.Order_ID = entity.Order_ID;
            if (saveChanges)
                return Context.SaveChanges();
            return 1;
        }
        public IQueryable<DeliveryNote> FilterDeliveryNotes(int ? orderId, string name, DateTime? date)
        {
            var sql = from dn in Entities
                      select dn;
            if (orderId.HasValue)
                {
                sql = sql.Where(dn => dn.Order_ID == orderId.Value);
            }
            if (!string.IsNullOrEmpty(name))
            {
                sql = sql.Where(dn => dn.Name.Contains(name));
            }
            if (date.HasValue)
            {
                sql = sql.Where(dn => dn.Date == date.Value);
            }
            return sql;
        }
        public bool ExistsForOrder(int orderId)
        {
            return Entities.Any(dn => dn.Order_ID == orderId);
        }

        public DeliveryNote CreateForOrder(int orderId, bool saveChanges = true)
        {
            // 1) kreiraj s privremenim name (ID ne znaš još)
            var dn = new DeliveryNote
            {
                Order_ID = orderId,
                Date = DateTime.Today,
                Name = "TEMP"
            };

            Entities.Add(dn);

            if (saveChanges)
            {
                Context.SaveChanges(); // tu se generira Id_DeliveryNote

                // 2) sad generiraj Name po ID-u i spremi
                dn.Name = $"DN-{DateTime.Today:yyyy}-{dn.Id_DeliveryNote:000000}";
                Context.SaveChanges();
            }

            return dn;
        }
        public IQueryable<DeliveryNoteRow> GetDeliveryNotesWithCustomer()
        {
            var sql =
                from dn in Entities
                join o in Context.Orders on dn.Order_ID equals o.Id_Order into og
                from o in og.DefaultIfEmpty()

                join u in Context.Users on o.ID_User equals u.ID_User into ug
                from u in ug.DefaultIfEmpty()

                select new DeliveryNoteRow
                {
                    Id_DeliveryNote = dn.Id_DeliveryNote,
                    Name = dn.Name,
                    Date = dn.Date,
                    Order_ID = dn.Order_ID,

                    Customer_ID = (u != null ? u.ID_User : 0),
                    CustomerName = (u != null && u.Type == "kupac") ? (u.FirstName + " " + u.LastName) : "",
                    CustomerAddress = (u != null && u.Type == "kupac") ? u.Adresa : ""
                };

            return sql;
        }

    }
}
