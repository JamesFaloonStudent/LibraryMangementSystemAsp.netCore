using jf_assigment_1.Models;
namespace jf_assigment_1.Services;

public interface IEquimentRepostiory
{
    public List<Equipment> GetAllEquiment();

    public List<Equipment> GetAvailableEquiment();
     public void AddEquiment(Equipment equiment);
     public void UpdateEquiment(Equipment equiment);
     public void DeleteEquiment(int id);
     public Equipment GetEquimentById(int id);
}
