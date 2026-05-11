using InfoDynamics.Dominio.Entidades;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InfoDynamics.Dominio.Entidades
{
    public class Vacacion
    {
     [Key]   public int id_vacacion { get; set; }

        public DateTime fecha_inicio { get; set; }

        public DateTime fecha_fin { get; set; }
        public DateTime fecha_solicito { get; set; }
        public DateTime fecha_aprobo { get; set; }

        public string estado { get; set; } = "Pendiente"; // 'Pendiente', 'Aprobada', 'Rechazada'

        public int no_usuario { get; set; }

        public int? id_administrador { get; set; } // nullable

        [Timestamp]

        // SE MODIFICO EL byte[]? RowVersion PARA PERMITIR VALORES NULOS, YA QUE EN ALGUNAS SITUACIONES PUEDE NO HABER UNA FILA VERSIÓN DISPONIBLE,
        // ESPECIALMENTE CUANDO SE CREA UN NUEVO REGISTRO O SE REALIZAN CAMBIOS EN LA ESTRUCTURA DE LA BASE DE DATOS. AL PERMITIR VALORES NULOS, SE EVITA QUE
        // EL SISTEMA LANCE EXCEPCIONES O ERRORES CUANDO NO HAYA UNA FILA VERSIÓN ASIGNADA, LO QUE MEJORA LA FLEXIBILIDAD Y ROBUSTEZ DEL CÓDIGo.
        //MODIFICAR CUANDO ESTE BD 
        public byte[]? RowVersion { get; set; } //= null!;

        [ForeignKey("no_usuario")]
        public virtual Usuario Solicitante { get; set; } = null!;

        [ForeignKey("id_administrador")]
        public virtual Usuario? Aprobador { get; set; }

        // Propiedades de navegación

    }
}
