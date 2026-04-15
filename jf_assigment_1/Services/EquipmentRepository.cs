using jf_assigment_1.Database;

namespace jf_assigment_1.Services
{
    public class EquipmentRepository(LibraryMangementDbContext dbContext) : IEquimentRepostiory
    {
        public void AddEquiment(Equipment equiment)
        {
            dbContext.Equipment.Add(equiment);
            dbContext.SaveChanges();
        }

        public void DeleteEquiment(int id)
        {
            Equipment? equiment = dbContext.Equipment.Find(id);
            if ( equiment != null )
            {
                dbContext.Equipment.Remove(equiment);
                dbContext.SaveChanges();

            } else
            {
                throw new Exception($"Equipment with id {id} not found.");
            }
        }

        public List<Equipment> GetAllEquiment()
        {
            return dbContext.Equipment.ToList();
        }
        

        public List<Equipment> GetAvailableEquiment()
        {
            return dbContext.Equipment.Where(e => e.IsAvailable).ToList();
        }

        public Equipment GetEquimentById(int id)
        {
            Equipment? equiment = dbContext.Equipment.Find(id);
            if (equiment != null)
            {
                return equiment;
            }

            throw new Exception($"Equipment with id {id} not found.");
        }

        public void UpdateEquiment(Equipment equiment)
        {
            Equipment? existingEquipment = dbContext.Equipment.Find(equiment.Id);
            if (existingEquipment != null)
            {
                existingEquipment.AssetTag = equiment.AssetTag;
                existingEquipment.DeviceName = equiment.DeviceName;
                existingEquipment.IsAvailable = equiment.IsAvailable;
                dbContext.SaveChanges();
                return;
            }

            throw new Exception($"Equipment to Update not Found");
        }
    }
}
