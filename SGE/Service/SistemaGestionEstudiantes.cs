using SGE.Entities;

namespace SGE.Service
{
    public class SistemaGestionEstudiantes
    {
        private Docente docenteActual;
        private List<Docente> docentes;

        public SistemaGestionEstudiantes()
        {
            docentes = new List<Docente>();
            InicializarDatosEjemplo();
        }

        private void InicializarDatosEjemplo()
        {
            // Crear docente ejemplo
            docenteActual = new Docente("DOC001", "Dr. Juan Pérez", "juan.perez@universidad.edu");
            docentes.Add(docenteActual);

            // Crear asignaturas ejemplo
            var programacion = new Asignatura("PROG101", "Programación Orientada a Objetos", 4);
            var basesDatos = new Asignatura("BD201", "Bases de Datos", 3);

            // Crear grupos
            var grupo1Prog = new Grupo("G1", "Lunes 8:00-10:00", "Aula 101");
            var grupo2Prog = new Grupo("G2", "Martes 14:00-16:00", "Aula 102");
            var grupo1BD = new Grupo("G1", "Miércoles 10:00-12:00", "Lab 201");

            // Agregar estudiantes de ejemplo a programación
            var est1 = new EstudiantePresencial("EST001", "Ana", "García", "ana.garcia@est.edu");
            var est2 = new EstudiantePresencial("EST002", "Carlos", "Rodríguez", "carlos.rod@est.edu");
            var est3 = new EstudianteDistancia("EST003", "María", "López", "maria.lopez@est.edu", "Plataforma Virtual");
            var est4 = new EstudianteDistancia("EST004", "Pedro", "Sánchez", "pedro.sanchez@est.edu", "Campus Online");

            grupo1Prog.AgregarEstudiante(est1);
            grupo1Prog.AgregarEstudiante(est2);
            grupo2Prog.AgregarEstudiante(est3);
            grupo1BD.AgregarEstudiante(est4);

            // Registrar algunas calificaciones de ejemplo
            est1.RegistrarCalificacion(new Calificacion("Examen", "Primer Parcial", 85));
            est1.RegistrarCalificacion(new Calificacion("Practica", "Laboratorio 1", 90));
            est2.RegistrarCalificacion(new Calificacion("Examen", "Primer Parcial", 65));
            est3.RegistrarCalificacion(new Calificacion("Proyecto", "Proyecto Final", 75));
            est4.RegistrarCalificacion(new Calificacion("Examen", "Parcial 1", 80));

            // Agregar grupos a asignaturas
            programacion.AgregarGrupo(grupo1Prog);
            programacion.AgregarGrupo(grupo2Prog);
            basesDatos.AgregarGrupo(grupo1BD);

            // Agregar asignaturas al docente
            docenteActual.AgregarAsignatura(programacion);
            docenteActual.AgregarAsignatura(basesDatos);
        }

        public void MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE GESTIÓN DE ESTUDIANTES ===");
            Console.WriteLine(docenteActual.ObtenerInformacion());
            Console.WriteLine("\nMENÚ PRINCIPAL:");
            Console.WriteLine("1. Gestionar Asignaturas");
            Console.WriteLine("2. Gestionar Grupos");
            Console.WriteLine("3. Gestionar Estudiantes");
            Console.WriteLine("4. Registrar Calificaciones");
            Console.WriteLine("5. Generar Reportes");
            Console.WriteLine("6. Salir");
            Console.Write("\nSeleccione una opción: ");
        }

        public void GestionarAsignaturas()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE ASIGNATURAS ===\n");

                var asignaturas = docenteActual.GetAsignaturas();
                if (asignaturas.Count == 0)
                {
                    Console.WriteLine("No hay asignaturas registradas.");
                }
                else
                {
                    for (int i = 0; i < asignaturas.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {asignaturas[i].Nombre} ({asignaturas[i].Codigo})");
                    }
                }

                Console.WriteLine("\n1. Ver detalles de asignatura");
                Console.WriteLine("2. Agregar nueva asignatura");
                Console.WriteLine("3. Volver al menú principal");
                Console.Write("\nSeleccione una opción: ");

                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            if (asignaturas.Count > 0)
                            {
                                Console.Write("Ingrese el número de la asignatura: ");
                                if (int.TryParse(Console.ReadLine(), out int numAsignatura) && numAsignatura >= 1 && numAsignatura <= asignaturas.Count)
                                {
                                    MostrarDetallesAsignatura(asignaturas[numAsignatura - 1]);
                                }
                            }
                            break;
                        case 2:
                            AgregarNuevaAsignatura();
                            break;
                        case 3:
                            return;
                    }
                }
            }
        }

        private void AgregarNuevaAsignatura()
        {
            Console.Clear();
            Console.WriteLine("=== NUEVA ASIGNATURA ===\n");

            Console.Write("Código: ");
            string codigo = Console.ReadLine();

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Créditos: ");
            if (int.TryParse(Console.ReadLine(), out int creditos))
            {
                var asignatura = new Asignatura(codigo, nombre, creditos);
                var resultado = docenteActual.AgregarAsignatura(asignatura);
                Console.WriteLine($"\n{resultado.Message}");
            }
            else
            {
                Console.WriteLine("\nError: Los créditos deben ser un número entero.");
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        private void MostrarDetallesAsignatura(Asignatura asignatura)
        {
            Console.Clear();
            Console.WriteLine(asignatura.ObtenerReporteGeneral());
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        public void GestionarEstudiantes()
        {
            var asignaturas = docenteActual.GetAsignaturas();
            if (asignaturas.Count == 0)
            {
                Console.WriteLine("No hay asignaturas registradas.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine("=== GESTIÓN DE ESTUDIANTES ===\n");
            Console.WriteLine("Seleccione una asignatura:");

            for (int i = 0; i < asignaturas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {asignaturas[i].Nombre}");
            }

            Console.Write("\nOpción: ");
            if (int.TryParse(Console.ReadLine(), out int opcionAsignatura) && opcionAsignatura >= 1 && opcionAsignatura <= asignaturas.Count)
            {
                var asignatura = asignaturas[opcionAsignatura - 1];
                GestionarEstudiantesAsignatura(asignatura);
            }
        }

        private void GestionarEstudiantesAsignatura(Asignatura asignatura)
        {
            var grupos = asignatura.GetGrupos();
            if (grupos.Count == 0)
            {
                Console.WriteLine("Esta asignatura no tiene grupos.");
                Console.ReadKey();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== ESTUDIANTES - {asignatura.Nombre} ===\n");
                Console.WriteLine("Seleccione un grupo:");

                for (int i = 0; i < grupos.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. Grupo {grupos[i].CodigoGrupo} - {grupos[i].TotalEstudiantes()} estudiantes");
                }

                Console.WriteLine("\n0. Volver atrás");
                Console.Write("\nOpción: ");

                if (int.TryParse(Console.ReadLine(), out int opcionGrupo))
                {
                    if (opcionGrupo == 0) return;

                    if (opcionGrupo >= 1 && opcionGrupo <= grupos.Count)
                    {
                        var grupo = grupos[opcionGrupo - 1];
                        GestionarEstudiantesGrupo(grupo);
                    }
                }
            }
        }

        private void GestionarEstudiantesGrupo(Grupo grupo)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== ESTUDIANTES - GRUPO {grupo.CodigoGrupo} ===\n");

                var estudiantes = grupo.GetEstudiantes();
                if (estudiantes.Count == 0)
                {
                    Console.WriteLine("No hay estudiantes en este grupo.");
                }
                else
                {
                    foreach (var estudiante in estudiantes)
                    {
                        Console.WriteLine(estudiante.MostrarInformacion());
                    }
                }

                Console.WriteLine("\n1. Agregar nuevo estudiante");
                Console.WriteLine("2. Ver detalles de estudiante");
                Console.WriteLine("3. Volver atrás");
                Console.Write("\nSeleccione una opción: ");

                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            AgregarNuevoEstudiante(grupo);
                            break;
                        case 2:
                            if (estudiantes.Count > 0)
                            {
                                Console.Write("Ingrese el código del estudiante: ");
                                string codigo = Console.ReadLine();
                                var estudiante = grupo.BuscarEstudiante(codigo);
                                if (estudiante != null)
                                {
                                    MostrarDetallesEstudiante(estudiante);
                                }
                                else
                                {
                                    Console.WriteLine("Estudiante no encontrado.");
                                    Console.ReadKey();
                                }
                            }
                            break;
                        case 3:
                            return;
                    }
                }
            }
        }

        private void AgregarNuevoEstudiante(Grupo grupo)
        {
            Console.Clear();
            Console.WriteLine("=== NUEVO ESTUDIANTE ===\n");

            Console.Write("Código: ");
            string codigo = Console.ReadLine();

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.WriteLine("\nTipo de estudiante:");
            Console.WriteLine("1. Presencial");
            Console.WriteLine("2. A distancia");
            Console.Write("Opción: ");

            Estudiante nuevoEstudiante = null;

            if (int.TryParse(Console.ReadLine(), out int tipo))
            {
                if (tipo == 1)
                {
                    nuevoEstudiante = new EstudiantePresencial(codigo, nombre, apellido, email);
                }
                else if (tipo == 2)
                {
                    Console.Write("Plataforma virtual: ");
                    string plataforma = Console.ReadLine();
                    nuevoEstudiante = new EstudianteDistancia(codigo, nombre, apellido, email, plataforma);
                }

                if (nuevoEstudiante != null)
                {
                    var resultado = grupo.AgregarEstudiante(nuevoEstudiante);
                    Console.WriteLine($"\n{resultado.Message}");
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        public void RegistrarCalificaciones()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR CALIFICACIONES ===\n");

            Console.Write("Ingrese el código del estudiante: ");
            string codigoEstudiante = Console.ReadLine();

            Estudiante estudiante = null;
            Grupo grupoEstudiante = null;

            // Buscar el estudiante en todas las asignaturas y grupos
            foreach (var asignatura in docenteActual.GetAsignaturas())
            {
                foreach (var grupo in asignatura.GetGrupos())
                {
                    var est = grupo.BuscarEstudiante(codigoEstudiante);
                    if (est != null)
                    {
                        estudiante = est;
                        grupoEstudiante = grupo;
                        break;
                    }
                }
                if (estudiante != null) break;
            }

            if (estudiante == null)
            {
                Console.WriteLine($"\nNo se encontró el estudiante con código {codigoEstudiante}");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine($"=== REGISTRAR CALIFICACIÓN PARA ===\n");
            Console.WriteLine(estudiante.MostrarInformacion());
            Console.WriteLine($"Grupo: {grupoEstudiante.CodigoGrupo}\n");

            Console.WriteLine("Tipo de calificación:");
            Console.WriteLine("1. Examen");
            Console.WriteLine("2. Práctica");
            Console.WriteLine("3. Proyecto");
            Console.Write("Opción: ");

            string tipoCalificacion = "";
            if (int.TryParse(Console.ReadLine(), out int tipo))
            {
                switch (tipo)
                {
                    case 1: tipoCalificacion = "Examen"; break;
                    case 2: tipoCalificacion = "Practica"; break;
                    case 3: tipoCalificacion = "Proyecto"; break;
                }
            }

            if (string.IsNullOrEmpty(tipoCalificacion))
            {
                Console.WriteLine("Tipo de calificación inválido.");
                Console.ReadKey();
                return;
            }

            Console.Write("Descripción: ");
            string descripcion = Console.ReadLine();

            Console.Write("Valor (0-100): ");
            if (double.TryParse(Console.ReadLine(), out double valor))
            {
                var calificacion = new Calificacion(tipoCalificacion, descripcion, valor);
                var resultado = estudiante.RegistrarCalificacion(calificacion);
                Console.WriteLine($"\n{resultado.Message}");
                Console.WriteLine($"Promedio actual: {estudiante.CalcularPromedio():F2}");
                Console.WriteLine($"Estado: {(estudiante.EstaAprobado() ? "APROBADO" : "REPROBADO")}");
            }
            else
            {
                Console.WriteLine("\nError: El valor debe ser un número.");
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        public void GenerarReportes()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== GENERAR REPORTES ===\n");

                var asignaturas = docenteActual.GetAsignaturas();
                if (asignaturas.Count == 0)
                {
                    Console.WriteLine("No hay asignaturas registradas.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("Seleccione una asignatura:");

                for (int i = 0; i < asignaturas.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {asignaturas[i].Nombre}");
                }

                Console.WriteLine("\n0. Reporte general de todas las asignaturas");
                Console.WriteLine("-1. Volver al menú principal");
                Console.Write("\nOpción: ");

                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    if (opcion == -1) return;

                    if (opcion == 0)
                    {
                        Console.Clear();
                        foreach (var asignatura in asignaturas)
                        {
                            Console.WriteLine(asignatura.ObtenerReporteGeneral());
                            Console.WriteLine("=".PadRight(50, '=') + "\n");
                        }
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                    }
                    else if (opcion >= 1 && opcion <= asignaturas.Count)
                    {
                        GenerarReportesAsignatura(asignaturas[opcion - 1]);
                    }
                }
            }
        }

        private void GenerarReportesAsignatura(Asignatura asignatura)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== REPORTES - {asignatura.Nombre} ===\n");

                var grupos = asignatura.GetGrupos();
                if (grupos.Count == 0)
                {
                    Console.WriteLine("Esta asignatura no tiene grupos.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("Seleccione un grupo para generar reporte:");

                for (int i = 0; i < grupos.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. Grupo {grupos[i].CodigoGrupo} - {grupos[i].PorcentajeAprobados():F2}% aprobados");
                }

                Console.WriteLine("\n0. Reporte de toda la asignatura");
                Console.WriteLine("-1. Volver atrás");
                Console.Write("\nOpción: ");

                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    if (opcion == -1) return;

                    if (opcion == 0)
                    {
                        Console.Clear();
                        Console.WriteLine(asignatura.ObtenerReporteGeneral());
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                    }
                    else if (opcion >= 1 && opcion <= grupos.Count)
                    {
                        var grupo = grupos[opcion - 1];
                        Console.Clear();
                        Console.WriteLine(grupo.ObtenerReporteCalificaciones());
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                    }
                }
            }
        }

        private void MostrarDetallesEstudiante(Estudiante estudiante)
        {
            Console.Clear();
            Console.WriteLine("=== DETALLES DEL ESTUDIANTE ===\n");
            Console.WriteLine(estudiante.MostrarInformacion());
            Console.WriteLine($"\nPromedio: {estudiante.CalcularPromedio():F2}");
            Console.WriteLine($"Estado: {(estudiante.EstaAprobado() ? "APROBADO" : "REPROBADO")}");

            var calificaciones = estudiante.GetCalificaciones();
            if (calificaciones.Count > 0)
            {
                Console.WriteLine("\nCalificaciones:");
                foreach (var cal in calificaciones)
                {
                    Console.WriteLine($"  - {cal}");
                }
            }
            else
            {
                Console.WriteLine("\nNo hay calificaciones registradas.");
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        public void Ejecutar()
        {
            bool salir = false;

            while (!salir)
            {
                MostrarMenuPrincipal();

                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            GestionarAsignaturas();
                            break;
                        case 2:
                            GestionarEstudiantes();
                            break;
                        case 3:
                            GestionarEstudiantes(); 
                            break;
                        case 4:
                            RegistrarCalificaciones();
                            break;
                        case 5:
                            GenerarReportes();
                            break;
                        case 6:
                            salir = true;
                            Console.WriteLine("\n¡Gracias por usar el sistema!");
                            break;
                        default:
                            Console.WriteLine("\nOpción inválida. Intente nuevamente.");
                            Console.ReadKey();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\nOpción inválida. Intente nuevamente.");
                    Console.ReadKey();
                }
            }
        }
    }
}
