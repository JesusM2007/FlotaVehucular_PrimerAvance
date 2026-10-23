using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Interfaces;
using MapsterMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Implementation
{
    public class ProveedorService : IProveedorService
    {
        private readonly IProveedorRepository _repository;
        private readonly IMapper _mapper;

        public ProveedorService(
            IProveedorRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<ProveedorListDto>>> GetAllAsync()
        {
            var proveedores = await _repository.GetAllAsync();

            var data = _mapper.Map<IEnumerable<ProveedorListDto>>(
                proveedores);

            return Result<IEnumerable<ProveedorListDto>>.Success(data);
        }

        public async Task<Result<ProveedorDetailDto>> GetByIdAsync(int id)
        {
            var proveedor = await _repository.GetByIdAsync(id);

            if (proveedor is null)
                return Result<ProveedorDetailDto>.Failure(
                    404, "Not Found", "El proveedor no existe.");

            var data = _mapper.Map<ProveedorDetailDto>(proveedor);

            return Result<ProveedorDetailDto>.Success(data);
        }

        public async Task<Result<ProveedorDetailDto>> AddAsync(
            ProveedorDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return Result<ProveedorDetailDto>.Failure(
                    400, "Bad Request", "El nombre es obligatorio.");

            var proveedor = _mapper.Map<Proveedor>(dto);
            proveedor.Nombre = dto.Nombre.Trim();
            proveedor.Activo = true;

            await _repository.AddAsync(proveedor);

            var data = _mapper.Map<ProveedorDetailDto>(proveedor);

            return Result<ProveedorDetailDto>.Success(
                data, 201, "Created",
                "Proveedor registrado correctamente.");
        }

        public async Task<Result<ProveedorDetailDto>> UpdateAsync(
            int id, ProveedorUpdateDto dto)
        {
            var actual = await _repository.GetByIdAsync(id);

            if (actual is null)
                return Result<ProveedorDetailDto>.Failure(
                    404, "Not Found", "El proveedor no existe.");

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return Result<ProveedorDetailDto>.Failure(
                    400, "Bad Request", "El nombre es obligatorio.");

            var proveedor = _mapper.Map<Proveedor>(dto);
            proveedor.IdProveedor = id;
            proveedor.Nombre = dto.Nombre.Trim();
            proveedor.Activo = dto.Activo;

            await _repository.UpdateAsync(proveedor);

            var data = _mapper.Map<ProveedorDetailDto>(proveedor);

            return Result<ProveedorDetailDto>.Success(
                data, 200, "OK",
                "Proveedor actualizado correctamente.");
        }

        public async Task<Result<int>> DeleteAsync(int id)
        {
            var proveedor = await _repository.GetByIdAsync(id);

            if (proveedor is null)
                return Result<int>.Failure(
                    404, "Not Found", "El proveedor no existe.");

            if (await _repository.TieneRepuestosAsync(id))
                return Result<int>.Failure(
                    409, "Conflict",
                    "No se puede eliminar un proveedor con repuestos asociados.");

            await _repository.DeleteAsync(id);

            return Result<int>.Success(
                id, 200, "OK",
                "Proveedor eliminado correctamente.");
        }
    }
}
