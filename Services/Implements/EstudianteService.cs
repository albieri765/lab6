using Lab06_Avilcape.Models;
using Lab06_Avilcape.Repository.Implements;
using LAB5_Albieri.DTOs.Estudiante;
using LAB5_Albieri.Services;


namespace Lab06_Avilcape_Albieri.Services.Implements
{
    public class EstudianteService : IEstudianteService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EstudianteService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<EstudianteDTO>> GetAll()
        {
            var repo = _unitOfWork.Repository<Estudiante>();
            var lista = await repo.GetAllAsync();

            return lista.Select(e => new EstudianteDTO
            {
                IdEstudiante = e.IdEstudiante,
                Nombre = e.Nombre,
                Edad = e.Edad,
                Direccion = e.Direccion,
                Telefono = e.Telefono,
                Correo = e.Correo
            });
        }

  
        public async Task<EstudianteDTO> Create(EstudianteDTO dto)
        {
            var repo = _unitOfWork.Repository<Estudiante>();

            var estudiante = new Estudiante
            {
                Nombre = dto.Nombre,
                Edad = dto.Edad,
                Direccion = dto.Direccion,
                Telefono = dto.Telefono,
                Correo = dto.Correo
            };

            await repo.InsertAsync(estudiante);
            await _unitOfWork.Complete();

            // devolver con ID generado
            dto.IdEstudiante = estudiante.IdEstudiante;

            return dto;
        }

       
        // =========================
        public async Task<EstudianteDTO?> Update(EstudianteDTO dto)
        {
            var repo = _unitOfWork.Repository<Estudiante>();

            if (dto.IdEstudiante == null)
                return null;

            var estudiante = await repo.GetByIdAsync(dto.IdEstudiante.Value);

            if (estudiante == null)
                return null;

            estudiante.Nombre = dto.Nombre;
            estudiante.Edad = dto.Edad;
            estudiante.Direccion = dto.Direccion;
            estudiante.Telefono = dto.Telefono;
            estudiante.Correo = dto.Correo;

            repo.Update(estudiante);
            await _unitOfWork.Complete();

            return dto;
        }

   
        public async Task<bool> Delete(int id)
        {
            var repo = _unitOfWork.Repository<Estudiante>();
            var estudiante = await repo.GetByIdAsync(id);

            if (estudiante == null)
                return false;

            repo.Delete(estudiante);
            await _unitOfWork.Complete();

            return true;
        }
    }
}