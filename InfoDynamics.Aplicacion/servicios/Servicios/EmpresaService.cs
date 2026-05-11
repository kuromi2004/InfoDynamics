using BCrypt.Net;
using InfoDynamics.Aplicacion.Abstracts;
using InfoDynamics.Aplicacion.CustomException;
using InfoDynamics.Aplicacion.dtos;
using InfoDynamics.Aplicacion.servicio.IServicios;
using InfoDynamics.Aplicacion.servicios.IServicios.IServicioMapping;
using InfoDynamics.Aplicacion.servicios.Servicios;
using InfoDynamics.Dominio.Entidades;
using InfoDynamics.Dominio.interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InfoDynamics.Aplicacion.servicios.Servicios
{
    public class EmpresaService
    {
        private readonly IGenericRepository<Empresa> _empresaRepo;

        private readonly IUnitOfWork _unitOfWork;

        public EmpresaService(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            _empresaRepo =
                _unitOfWork.Repository<Empresa>();
        }

        public async Task<Empresa> CreateFromDtoAsync(
            EmpresaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                throw new ValidationException(
                    "El nombre de la empresa es obligatorio.");
            }

            var empresaExistente =
                await _empresaRepo.GetAsync(
                    e => e.nombre.ToLower() ==
                    dto.Nombre.ToLower());

            if (empresaExistente != null)
            {
                throw new ConflictException(
                    $"La empresa {dto.Nombre} ya existe.");
            }

            var empresa = new Empresa
            {
                id_empresa = dto.IDEmpresa,

                nombre = dto.Nombre,

                descripcion = dto.descripcion,

                RowVersion =
                    Guid.NewGuid().ToByteArray()
            };

            try
            {
                await _empresaRepo.AddAsync(empresa);

                await _unitOfWork.SaveChangesAsync();

                return empresa;
            }

            catch (Exception ex)
            {
                throw new Exception(
                    "Ocurrió un error al registrar la empresa.",
                    ex);
            }
        }

        public async Task<Empresa?> FindByIdAsync(
            int id)
        {
            var empresa =
                await _empresaRepo
                    .GetByIdAsync(id);

            if (empresa == null)
            {
                throw new EntityNotFoundException(
                    $"No se encontró la empresa con ID {id}.");
            }

            return empresa;
        }
    }
}
