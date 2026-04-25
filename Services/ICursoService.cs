using Lab06_Avilcape.DTOs.Curso;


namespace LAB5_Albieri.Services
{
    public interface ICursoService
    {
        Task<IEnumerable<CursoResponseDTO>> Get();
        Task<CursoResponseDTO> Create(CursoCreateDTO dto);
        Task<CursoResponseDTO?> Update(CursoUpdateDTO dto);
        Task<bool> Delete(int id);
    }
}