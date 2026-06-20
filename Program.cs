using System;

namespace AgendaClinicaUEA
{
    // He definido esta clase para representar la entidad del Paciente.
    // Aplico encapsulación completa mediante propiedades auto-implementadas.
    public class Paciente
    {
        public string Nombre { get; private set; }
        public string Cedula { get; private set; }

        // Diseñé este constructor para asegurar que ningún paciente sea registrado con datos vacíos,
        // lanzando una excepción si no se cumplen los requisitos mínimos.
        public Paciente(string nombre, string cedula)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(cedula))
            {
                throw new ArgumentException("Los datos del paciente no pueden estar vacíos o contener solo espacios.");
            }
            Nombre = nombre.Trim();
            Cedula = cedula.Trim();
        }
    }

    // He seleccionado un 'readonly record struct' para representar los turnos.
    // Al ser una estructura inmutable que se almacena en la pila (Stack), optimizo el rendimiento
    // del sistema al trabajar dentro de colecciones anidadas masivas.
    public readonly record struct Turno(DateTime Fecha, string Especialidad, Paciente Paciente);

    // He implementado esta segunda clase encargada exclusivamente de la gestión y manipulación
    // de la estructura de datos interna (Jagged Array), abstrayendo la lógica del flujo principal.
    public class GestorAgenda
    {
        // Declaro la matriz escalonada de forma privada para garantizar el principio de encapsulamiento.
        private readonly Turno[][] _agendaSemanal;
        private const int TotalFilas = 33;
        private const int TurnosPorFila = 5;

        public GestorAgenda()
        {
            // Inicializo la estructura reservando los bloques de memoria requeridos.
            _agendaSemanal = new Turno[TotalFilas][];
            for (int i = 0; i < _agendaSemanal.Length; i++)
            {
                _agendaSemanal[i] = new Turno[TurnosPorFila];
            }
        }

        // Método que diseñé para buscar un bloque de memoria vacío y registrar un nuevo turno.
        public bool RegistrarTurno(string nombre, string cedula, string especialidad)
        {
            if (string.IsNullOrWhiteSpace(especialidad))
            {
                throw new ArgumentException("La especialidad médica no puede estar vacía.");
            }

            Paciente nuevoPaciente = new Paciente(nombre, cedula);
            Turno nuevoTurno = new Turno(DateTime.Now, especialidad.Trim(), nuevoPaciente);

            // Recorro la estructura bidimensional mediante bucles anidados en busca de un espacio libre.
            for (int i = 0; i < _agendaSemanal.Length; i++)
            {
                for (int j = 0; j < _agendaSemanal[i].Length; j++)
                {
                    // Al ser un struct, si el Paciente es null significa que el bloque está limpio.
                    if (_agendaSemanal[i][j].Paciente == null)
                    {
                        _agendaSemanal[i][j] = nuevoTurno;
                        return true; 
                    }
                }
            }
            return false;
        }

        // He implementado este método para retornar los turnos ocupados y presentarlos en formato de reporte.
        public void MostrarAgendaCompleta()
        {
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine(string.Format("{0,-15} | {1,-12} | {2,-18} | {3,-20}", "Bloque", "Cédula", "Paciente", "Especialidad"));
            Console.WriteLine("--------------------------------------------------------------------------------");

            bool hayTurnos = false;

            for (int i = 0; i < _agendaSemanal.Length; i++)
            {
                for (int j = 0; j < _agendaSemanal[i].Length; j++)
                {
                    if (_agendaSemanal[i][j].Paciente != null)
                    {
                        Turno turnoActual = _agendaSemanal[i][j];
                        Console.WriteLine(string.Format("Bloque [{0:00},{1:00}] | {2,-12} | {3,-18} | {4,-20}", 
                            i, j, turnoActual.Paciente.Cedula, turnoActual.Paciente.Nombre, turnoActual.Especialidad));
                        hayTurnos = true;
                    }
                }
            }

            if (!hayTurnos)
            {
                Console.WriteLine(" No existen turnos registrados en la estructura actual.");
            }
            Console.WriteLine("--------------------------------------------------------------------------------");
        }

        // Método diseñado para realizar búsquedas específicas por el número de cédula del paciente.
        public bool ConsultarPorCedula(string buscarCedula)
        {
            if (string.IsNullOrWhiteSpace(buscarCedula)) return false;

            bool encontrado = false;
            string cedulaLimpia = buscarCedula.Trim();

            for (int i = 0; i < _agendaSemanal.Length; i++)
            {
                for (int j = 0; j < _agendaSemanal[i].Length; j++)
                {
                    if (_agendaSemanal[i][j].Paciente != null && _agendaSemanal[i][j].Paciente.Cedula == cedulaLimpia)
                    {
                        Turno t = _agendaSemanal[i][j];
                        Console.WriteLine("\n>>> REGISTRO LOCALIZADO CON ÉXITO <<<");
                        Console.WriteLine($"Ubicación en Matriz : Bloque [{i},{j}]");
                        Console.WriteLine($"Nombre del Paciente : {t.Paciente.Nombre}");
                        Console.WriteLine($"Especialidad Médica : {t.Especialidad}");
                        Console.WriteLine($"Fecha de Emisión    : {t.Fecha}");
                        Console.WriteLine("------------------------------------------------");
                        encontrado = true;
                    }
                }
            }
            return encontrado;
        }
    }

    class Program
    {
        static void Main()
        {
            // Instancio la clase de lógica de negocio para operar de forma modular y ordenada.
            GestorAgenda gestor = new GestorAgenda();
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("         SISTEMA DE AGENDA CLÍNICA UEA            ");
                Console.WriteLine("==================================================");
                Console.WriteLine(" 1. Registrar Turno de Paciente");
                Console.WriteLine(" 2. Visualizar Agenda Completa");
                Console.WriteLine(" 3. Consultar Turno por Cédula");
                Console.WriteLine(" 4. Salir");
                Console.WriteLine("==================================================");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine(">>> REGISTRAR NUEVO TURNO <<<");
                        Console.Write("Nombre del Paciente: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Cédula del Paciente: ");
                        string cedula = Console.ReadLine();
                        Console.Write("Especialidad Médica: ");
                        string especialidad = Console.ReadLine();

                        // He implementado bloques try-catch para capturar excepciones en tiempo de ejecución,
                        // evitando de este modo fallos críticos en el aplicativo si el usuario ingresa datos nulos.
                        try
                        {
                            bool guardado = gestor.RegistrarTurno(nombre, cedula, especialidad);
                            if (guardado)
                            {
                                Console.WriteLine("\nTurno asignado correctamente.");
                            }
                            else
                            {
                                Console.WriteLine("\n[ERROR] Capacidad de datos al límite.");
                            }
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"\n[ERROR DE VALIDACIÓN] {ex.Message}");
                        }
                        
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine(">>> REPORTE GENERAL DE LA AGENDA SEMANAL <<<");
                        gestor.MostrarAgendaCompleta();
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine(">>> CONSULTA FILTRADA POR PARÁMETRO <<<");
                        Console.Write("Ingrese numero de cédula a buscar: ");
                        string buscarCedula = Console.ReadLine();

                        if (!gestor.ConsultarPorCedula(buscarCedula))
                        {
                            Console.WriteLine("\n No se encontraron registros ingresado/ intente nuevamente.");
                        }

                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "4":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("\n Opción no válida. Intente nuevamente.");
                        System.Threading.Thread.Sleep(1200);
                        break;
                }
            }
        }
    }
}
