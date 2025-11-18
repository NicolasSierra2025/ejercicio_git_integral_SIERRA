namespace ejercicio_git_integral_SIERRA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InstanciaVirtual[] maquinasVirtuales = new InstanciaVirtual[]
            {
                new InstanciaProcesoDatos("ProcData_A", "3.2", "Windows", 0, "http://servidor.com/origen1", "http://servidor.com/destino1"),

                new InstanciaProcesoDatos("ProcData_B", "1.9", "Linux", 0, "http://misdatos.com/origen2", "http://misdatos.com/destino2"),

                new InstanciaAplicacion("AppCore_01", "4.1", "Windows Server", 0, "Python", "3.11", "http://base.com/app1"),

                new InstanciaAplicacion("AppCore_02", "2.8", "Linux", 0, "NodeJS", "20.0", "http://base.com/app2"),
            };

            foreach (var maquina in maquinasVirtuales)
            {
                maquina.Levantar();
                Console.WriteLine(" ");
            }

            foreach (var maquina in maquinasVirtuales)
            {
                maquina.Bajar();
                Console.WriteLine(" ");
            }
        }
    }

    class InstanciaVirtual
    {
        public string nombre;
        public string version;
        public string sistemaOperativo;
        public int estado;

        public InstanciaVirtual() { }

        public InstanciaVirtual(string nombre, string version, string sistemaOperativo, int estado)
        {
            this.nombre = nombre;
            this.version = version;
            this.sistemaOperativo = sistemaOperativo;
            this.estado = estado;
        }

        public virtual void Levantar()
        {
            this.estado = 1;
            Console.WriteLine("La instancia " + this.nombre + " se levantó correctamente.");
        }

        public void Bajar()
        {
            this.estado = 0;
            Console.WriteLine("La instancia " + this.nombre + " se bajó correctamente.");
        }
    }

    class InstanciaProcesoDatos : InstanciaVirtual
    {
        public string datosOrigen;
        public string datosFin;

        public InstanciaProcesoDatos() { }

        public InstanciaProcesoDatos(string nombre, string version, string sistemaOperativo, int estado, string datosOrigen, string datosFin) : base(nombre, version, sistemaOperativo, estado)
        {
            this.datosOrigen = datosOrigen;
            this.datosFin = datosFin;
        }

        public override void Levantar()
        {
            if (VerificarAcceso(this.datosOrigen) && VerificarAcceso(this.datosFin))
            {
                this.estado = 1;
                Console.WriteLine("Instancia " + this.nombre + " levantada correctamente.");
                Console.WriteLine("Acceso a datos de origen almacenados: " + this.datosOrigen);
                Console.WriteLine("Acceso a datos de fin almacenados: " + this.datosFin);
            }
            else
            {
                Console.WriteLine("No se puede levantar la instancia " + this.nombre + ". Acceso a datos fallido.");
            }
        }

        private bool VerificarAcceso(string datos)
        {
            return datos != "";
        }
    }

    class InstanciaAplicacion : InstanciaVirtual
    {
        public string lenguajeProgramacion;
        public string versionLenguaje;
        public string baseDatos;

        public InstanciaAplicacion()
        {

        }

        public InstanciaAplicacion(string nombre, string version, string sistemaOperativo, int estado, string lenguajeProgramacion, string versionLenguaje, string baseDatos) : base(nombre, version, sistemaOperativo, estado)
        {
            this.lenguajeProgramacion = lenguajeProgramacion;
            this.versionLenguaje = versionLenguaje;
            this.baseDatos = baseDatos;
        }

        public override void Levantar()
        {
            if (VerificarLenguaje() && VerificarBaseDatos())
            {
                this.estado = 1;
                Console.WriteLine("Instancia de aplicación " + this.nombre + " levantada correctamente.");
                Console.WriteLine("Lenguaje instalado: " + this.lenguajeProgramacion + " (Versión: " + this.versionLenguaje + ")");
                Console.WriteLine("Acceso a la base de datos almacenada: " + this.baseDatos);
            }
            else
            {
                Console.WriteLine("No se pudo levantar la instancia de aplicación " + this.nombre + ".");
            }
        }

        private bool VerificarLenguaje()
        {
            return true;
        }

        private bool VerificarBaseDatos()
        {
            return true;
        }
    }
}