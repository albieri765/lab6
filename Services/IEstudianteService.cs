using LAB5_Albieri.DTOs.Estudiante;

namespace LAB5_Albieri.Services
{
    public interface IEstudianteService
    {
        Task<IEnumerable<EstudianteDTO>> GetAll();
        Task<EstudianteDTO> Create(EstudianteDTO dto);
        Task<EstudianteDTO?> Update(EstudianteDTO dto);
        Task<bool> Delete(int id);
    }
}