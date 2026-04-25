using Lab06_Avilcape.DTOs.Curso;
using Lab06_Avilcape.Models;
using Lab06_Avilcape.Repository.Implements;

namespace LAB5_Albieri.Services
{
    public class CursoService : ICursoService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CursoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ✅ GET
        public async Task<IEnumerable<CursoResponseDTO>> Get()
        {
            var cursos = await _unitOfWork.Repository<Curso>().GetAllAsync();

            return cursos.Select(c => new CursoResponseDTO
            {
                IdCurso = c.IdCurso,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion,
                Creditos = c.Creditos
            });
        }

        // ✅ CREATE
        public async Task<CursoResponseDTO> Create(CursoCreateDTO dto)
        {
            var curso = new Curso
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Creditos = dto.Creditos
            };

            await _unitOfWork.Repository<Curso>().InsertAsync(curso);
            await _unitOfWork.Complete();

            return new CursoResponseDTO
            {
                IdCurso = curso.IdCurso,
                Nombre = curso.Nombre,
                Descripcion = curso.Descripcion,
                Creditos = curso.Creditos
            };
        }

        // ✅ UPDATE
        public async Task<CursoResponseDTO?> Update(CursoUpdateDTO dto)
        {
            var repo = _unitOfWork.Repository<Curso>();
            var curso = await repo.GetByIdAsync(dto.IdCurso);

            if (curso == null)
                return null;

            curso.Nombre = dto.Nombre;
            curso.Descripcion = dto.Descripcion;
            curso.Creditos = dto.Creditos;

            repo.Update(curso);
            await _unitOfWork.Complete();

            return new CursoResponseDTO
            {
                IdCurso = curso.IdCurso,
                Nombre = curso.Nombre,
                Descripcion = curso.Descripcion,
                Creditos = curso.Creditos
            };
        }

        // ✅ DELETE
        public async Task<bool> Delete(int id)
        {
            var repo = _unitOfWork.Repository<Curso>();
            var curso = await repo.GetByIdAsync(id);

            if (curso == null)
                return false;

            repo.Delete(curso);
            await _unitOfWork.Complete();

            return true;
        }
    }
}