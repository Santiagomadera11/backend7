using Syspharma.Data.Repositories;
using Syspharma.Domain.DTOs;

namespace Syspharma.Business.Services
{
    public interface IEgresoConsultorioService
    {
        Task<List<EgresoConsultorioDto>> ObtenerTodos();
        Task<EgresoConsultorioDto> Crear(EgresoConsultorioGuardarDto dto, int usuarioId);
        Task<EgresoConsultorioDto> Actualizar(int id, EgresoConsultorioGuardarDto dto);
        Task<EgresoConsultorioDto> Anular(int id, string motivo, int usuarioId);
    }

    public class EgresoConsultorioService : IEgresoConsultorioService
    {
        private readonly IEgresoConsultorioRepository _repo;
        public EgresoConsultorioService(IEgresoConsultorioRepository repo) => _repo = repo;

        public Task<List<EgresoConsultorioDto>> ObtenerTodos() => _repo.ObtenerTodos();
        public Task<EgresoConsultorioDto> Crear(EgresoConsultorioGuardarDto dto, int usuarioId) => _repo.Crear(dto, usuarioId);
        public Task<EgresoConsultorioDto> Actualizar(int id, EgresoConsultorioGuardarDto dto) => _repo.Actualizar(id, dto);
        public Task<EgresoConsultorioDto> Anular(int id, string motivo, int usuarioId) => _repo.Anular(id, motivo, usuarioId);
    }
}
