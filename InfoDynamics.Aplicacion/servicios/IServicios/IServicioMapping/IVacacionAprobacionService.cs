using InfoDynamics.Aplicacion.dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace InfoDynamics.Aplicacion.servicios.IServicios.IServicioMapping
{
    public interface IVacacionAprobacionService
    {
        Task EvaluarVacacionAsync(
            VacacionDto.VacacionAprobacionDTO dto);
    }
}
