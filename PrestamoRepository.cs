using System;
using System.Collections.Generic;
using System.Linq;

namespace Gestordeprestamo
{
    internal static class PrestamoRepository
    {
        private static readonly List<MaterialPrestamo> _materiales = new List<MaterialPrestamo>
        {
            new MaterialPrestamo { Clave = "MAT-ESP32", Descripcion = "Módulo ESP32 WROOM", Laboratorio = "Electrónica", CostoDevolucion = 250m },
            new MaterialPrestamo { Clave = "MAT-MULT", Descripcion = "Multímetro digital", Laboratorio = "Electrónica", CostoDevolucion = 450m },
            new MaterialPrestamo { Clave = "MAT-OSC", Descripcion = "Osciloscopio 100 MHz", Laboratorio = "Electrónica", CostoDevolucion = 1200m },
            new MaterialPrestamo { Clave = "MAT-ARD", Descripcion = "Arduino UNO", Laboratorio = "Cómputo", CostoDevolucion = 350m },
            new MaterialPrestamo { Clave = "MAT-MEC", Descripcion = "Kit de mecánica básica", Laboratorio = "Mecánica", CostoDevolucion = 300m },
            new MaterialPrestamo { Clave = "MAT-CAU", Descripcion = "Cautín de precisión", Laboratorio = "Electrónica", CostoDevolucion = 180m }
        };

        private static readonly List<EjemplarPrestamo> _ejemplares = new List<EjemplarPrestamo>
        {
            new EjemplarPrestamo { Id = "EJ-001", ClaveMaterial = "MAT-ESP32", Laboratorio = "Electrónica" },
            new EjemplarPrestamo { Id = "EJ-002", ClaveMaterial = "MAT-ESP32", Laboratorio = "Electrónica" },
            new EjemplarPrestamo { Id = "EJ-003", ClaveMaterial = "MAT-MULT", Laboratorio = "Electrónica", Disponible = false },
            new EjemplarPrestamo { Id = "EJ-004", ClaveMaterial = "MAT-MULT", Laboratorio = "Electrónica" },
            new EjemplarPrestamo { Id = "EJ-005", ClaveMaterial = "MAT-OSC", Laboratorio = "Electrónica" },
            new EjemplarPrestamo { Id = "EJ-006", ClaveMaterial = "MAT-OSC", Laboratorio = "Electrónica" },
            new EjemplarPrestamo { Id = "EJ-007", ClaveMaterial = "MAT-ARD", Laboratorio = "Cómputo", Disponible = false },
            new EjemplarPrestamo { Id = "EJ-008", ClaveMaterial = "MAT-MEC", Laboratorio = "Mecánica" },
            new EjemplarPrestamo { Id = "EJ-009", ClaveMaterial = "MAT-CAU", Laboratorio = "Electrónica" },
            new EjemplarPrestamo { Id = "EJ-010", ClaveMaterial = "MAT-ESP32", Laboratorio = "Electrónica" }
        };

        private static readonly List<Prestamo> _prestamos = CrearPrestamosIniciales();
        private static int _consecutivo = 15;

        public static IReadOnlyList<MaterialPrestamo> Materiales => _materiales;

        public static string SiguienteFolio()
        {
            return $"PREST-{_consecutivo:0000}";
        }

        public static void ConsumirFolio()
        {
            _consecutivo++;
        }

        public static IReadOnlyList<EjemplarPrestamo> EjemplaresDisponibles(string claveMaterial)
        {
            return _ejemplares
                .Where(e => e.Disponible && e.ClaveMaterial == claveMaterial)
                .OrderBy(e => e.Id)
                .ToList();
        }

        public static MaterialPrestamo? BuscarMaterial(string clave)
        {
            return _materiales.FirstOrDefault(m => m.Clave == clave);
        }

        public static Prestamo? BuscarPrestamo(string folio)
        {
            return _prestamos.FirstOrDefault(p => string.Equals(p.Folio, folio, StringComparison.OrdinalIgnoreCase));
        }

        public static IReadOnlyList<Prestamo> PrestamosDeAlumno(string matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula))
            {
                return Array.Empty<Prestamo>();
            }

            return _prestamos
                .Where(p => string.Equals(p.Matricula, matricula.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public static void RegistrarPrestamo(Prestamo prestamo)
        {
            if (prestamo == null) throw new ArgumentNullException(nameof(prestamo));
            if (prestamo.Ejemplares.Count == 0) throw new InvalidOperationException("El préstamo debe incluir al menos un ejemplar.");
            if (BuscarPrestamo(prestamo.Folio) != null) throw new InvalidOperationException($"El folio {prestamo.Folio} ya está registrado.");

            foreach (var item in prestamo.Ejemplares)
            {
                var ejemplar = _ejemplares.FirstOrDefault(e => e.Id == item.EjemplarId);
                if (ejemplar == null) throw new InvalidOperationException($"El ejemplar {item.EjemplarId} no existe.");
                if (!ejemplar.Disponible) throw new InvalidOperationException($"El ejemplar {item.EjemplarId} ya no está disponible.");
            }

            foreach (var item in prestamo.Ejemplares)
            {
                var ejemplar = _ejemplares.First(e => e.Id == item.EjemplarId);
                ejemplar.Disponible = false;
            }

            _prestamos.Add(prestamo);
        }

        public static void RegistrarDevolucion(Prestamo prestamo, IList<string> entregados, string estatus, string observaciones)
        {
            if (prestamo == null) throw new ArgumentNullException(nameof(prestamo));

            foreach (var id in entregados)
            {
                var ejemplar = _ejemplares.FirstOrDefault(e => e.Id == id);
                if (ejemplar != null) ejemplar.Disponible = true;
                if (!prestamo.EjemplaresDevueltos.Contains(id)) prestamo.EjemplaresDevueltos.Add(id);
            }

            prestamo.Estatus = estatus;
            if (!string.IsNullOrWhiteSpace(observaciones)) prestamo.Observaciones = observaciones;
        }

        private static List<Prestamo> CrearPrestamosIniciales()
        {
            var lista = new List<Prestamo>();

            var prestamo = new Prestamo
            {
                Folio = "PREST-0014",
                Matricula = "A01234567",
                NombreAlumno = "Patricio López",
                FechaPrestamo = DateTime.Today.AddDays(-5),
                FechaDevolucion = DateTime.Today.AddDays(1),
                Observaciones = "Préstamo para práctica de laboratorio.",
                Estatus = "ACTIVO"
            };

            prestamo.Ejemplares.Add(new EjemplarEnPrestamo
            {
                EjemplarId = "EJ-003",
                Clave = "MAT-MULT",
                MaterialDescripcion = "Multímetro digital",
                Laboratorio = "Electrónica",
                CostoDevolucion = 450m
            });

            prestamo.Ejemplares.Add(new EjemplarEnPrestamo
            {
                EjemplarId = "EJ-007",
                Clave = "MAT-ARD",
                MaterialDescripcion = "Arduino UNO",
                Laboratorio = "Cómputo",
                CostoDevolucion = 350m
            });

            lista.Add(prestamo);
            return lista;
        }
    }
}
