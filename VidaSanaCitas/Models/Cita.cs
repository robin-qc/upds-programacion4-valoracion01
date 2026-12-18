using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace VidaSanaCitas.Models
{
    public class Cita : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del paciente es obligatorio. Escriba nombre y apellido (entre 3 y 60 caracteres).")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 60 caracteres. Verifique e intente de nuevo.")]
        [Display(Name = "Paciente")]
        public string Paciente { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cédula de identidad es obligatoria. Ingrese entre 5 y 8 dígitos sin espacios ni guiones.")]
        [RegularExpression(@"^\d{5,8}$", ErrorMessage = "La cédula debe contener solo dígitos, entre 5 y 8 números (ej: 12345678).")]
        [Display(Name = "Cédula de identidad")]
        public string Cedula { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria. Seleccione una fecha válida en el calendario.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una especialidad de la lista (Medicina general, Pediatría u Odontología).")]
        [Display(Name = "Especialidad")]
        public string Especialidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de la cita es obligatoria. Seleccione hoy o una fecha posterior (no domingos).")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de la cita")]
        public DateTime? FechaCita { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una hora de la lista (entre 08:00 y 18:00).")]
        [Display(Name = "Hora")]
        public string Hora { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "El motivo no puede superar los 200 caracteres. Resuma el texto para continuar.")]
        [Display(Name = "Motivo de la consulta")]
        public string? MotivoConsulta { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var hoy = DateTime.Today;

            // Validar fecha de nacimiento no futura
            if (FechaNacimiento.HasValue && FechaNacimiento.Value.Date > hoy)
            {
                yield return new ValidationResult(
                    "La fecha de nacimiento no puede ser futura. Seleccione una fecha igual o anterior a hoy.",
                    new[] { nameof(FechaNacimiento) });
            }

            // Validar edad < 15 años si la especialidad es Pediatría
            if (Especialidad == "Pediatría" && FechaNacimiento.HasValue && FechaNacimiento.Value.Date <= hoy)
            {
                int edad = hoy.Year - FechaNacimiento.Value.Year;
                if (FechaNacimiento.Value.Date > hoy.AddYears(-edad)) edad--;

                if (edad >= 15)
                {
                    yield return new ValidationResult(
                        "La especialidad Pediatría es solo para menores de 15 años. Cambie la especialidad o verifique la fecha de nacimiento.",
                        new[] { nameof(Especialidad) });
                }
            }

            // Validar fecha de cita: de hoy en adelante y no domingo
            if (FechaCita.HasValue)
            {
                if (FechaCita.Value.Date < hoy)
                {
                    yield return new ValidationResult(
                        "La fecha de la cita no puede ser anterior a hoy. Seleccione la fecha de hoy o una futura.",
                        new[] { nameof(FechaCita) });
                }
                else if (FechaCita.Value.DayOfWeek == DayOfWeek.Sunday)
                {
                    yield return new ValidationResult(
                        "No se atiende los domingos. Seleccione un día entre lunes y sábado.",
                        new[] { nameof(FechaCita) });
                }
            }

            // Validar lista de especialidades permitidas
            string[] especialidadesValidas = { "Medicina general", "Pediatría", "Odontología" };
            if (!string.IsNullOrEmpty(Especialidad) && !especialidadesValidas.Contains(Especialidad))
            {
                yield return new ValidationResult(
                    "Especialidad no válida. Elija Medicina general, Pediatría u Odontología.",
                    new[] { nameof(Especialidad) });
            }
        }
    }
}