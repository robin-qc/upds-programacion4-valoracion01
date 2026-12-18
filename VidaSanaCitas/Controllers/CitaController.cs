using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using VidaSanaCitas.Models;

namespace VidaSanaCitas.Controllers
{
    public class CitaController : Controller
    {
        // Almacenamiento en memoria con datos de ejemplo para probar el listado de inmediato
        private static readonly List<Cita> _citas = new()
        {
            new Cita
            {
                Id = 1,
                Paciente = "María Elena Gómez",
                Cedula = "7845123",
                FechaNacimiento = new DateTime(1992, 5, 14),
                Especialidad = "Medicina general",
                FechaCita = DateTime.Today,
                Hora = "09:00",
                MotivoConsulta = "Control de presión arterial"
            },
            new Cita
            {
                Id = 2,
                Paciente = "Mateo Vargas",
                Cedula = "9812345",
                FechaNacimiento = DateTime.Today.AddYears(-8),
                Especialidad = "Pediatría",
                FechaCita = DateTime.Today,
                Hora = "11:30",
                MotivoConsulta = "Fiebre leve"
            },
            new Cita
            {
                Id = 3,
                Paciente = "Carlos Andrés Quispe",
                Cedula = "6543210",
                FechaNacimiento = new DateTime(1988, 10, 2),
                Especialidad = "Odontología",
                FechaCita = DateTime.Today.AddDays(1).DayOfWeek == DayOfWeek.Sunday
                    ? DateTime.Today.AddDays(2)
                    : DateTime.Today.AddDays(1),
                Hora = "15:00",
                MotivoConsulta = "Limpieza dental"
            }
        };

        private static int _nextId = 4;

        public IActionResult Index(string? especialidad)
        {
            IEnumerable<Cita> consulta = _citas;

            if (!string.IsNullOrWhiteSpace(especialidad) && especialidad != "Todas")
            {
                consulta = consulta.Where(c => c.Especialidad == especialidad);
            }

            var listaOrdenada = consulta
                .OrderBy(c => c.FechaCita)
                .ThenBy(c => c.Hora)
                .ToList();

            ViewBag.EspecialidadSeleccionada = string.IsNullOrWhiteSpace(especialidad) ? "Todas" : especialidad;
            ViewBag.TotalCitas = listaOrdenada.Count;

            return View(listaOrdenada);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            CargarListasDesplegables();
            return View(new Cita());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Cita cita)
        {
            if (!ModelState.IsValid)
            {
                CargarListasDesplegables();
                // Retorna la misma vista con el modelo para NO borrar lo que ya se escribió
                return View(cita);
            }

            cita.Id = _nextId++;
            _citas.Add(cita);

            TempData["MensajeExito"] = $"Cita registrada correctamente para {cita.Paciente} ({cita.FechaCita:dd/MM/yyyy} a las {cita.Hora}).";
            return RedirectToAction(nameof(Index));
        }

        private void CargarListasDesplegables()
        {
            ViewBag.Especialidades = new List<string>
            {
                "Medicina general",
                "Pediatría",
                "Odontología"
            };

            var horas = new List<string>();
            for (int h = 8; h <= 18; h++)
            {
                horas.Add($"{h:D2}:00");
                if (h < 18)
                {
                    horas.Add($"{h:D2}:30");
                }
            }
            ViewBag.Horas = horas;
        }
    }
}