using System;
using System.Diagnostics;
using System.Text;

namespace EDD_ListaEnlazada_ShairAlexanderLozadaMartinez
{
    public class MiListaEnlazada
    {
        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;

        public bool EstaVacia => _inicio == null;
        public int Cantidad => _cantidad;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

     
        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);
            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }

       
        public bool Insertar(int dato, int posicion)
        {
            if (posicion < 0 || posicion > _cantidad)
                return false;

            if (posicion == _cantidad)
            {
                Agregar(dato);
                return true;
            }

            Nodo nuevo = new Nodo(dato);
            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else
            {
                Nodo actual = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente;
                }
                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }
            _cantidad++;
            return true;
        }

      
        public bool EliminarPorPosicion(int posicion)
        {
            if (EstaVacia || posicion < 0 || posicion >= _cantidad)
                return false;

            if (posicion == 0)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null) _fin = null;
            }
            else
            {
                Nodo actual = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = actual.Siguiente.Siguiente;
                if (actual.Siguiente == null) _fin = actual;
            }
            _cantidad--;
            return true;
        }

       
        public bool EliminarPorValor(int valor)
        {
            if (EstaVacia) return false;

            if (_inicio.Dato == valor)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null) _fin = null;
                _cantidad--;
                return true;
            }

            Nodo actual = _inicio;
            while (actual.Siguiente != null && actual.Siguiente.Dato != valor)
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente != null)
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
                if (actual.Siguiente == null) _fin = actual;
                _cantidad--;
                return true;
            }

            return false;
        }

   
        public bool Cambiar(int posicion, int nuevoValor)
        {
            if (posicion < 0 || posicion >= _cantidad)
                return false;

            Nodo actual = _inicio;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente;
            }
            actual.Dato = nuevoValor;
            return true;
        }


        public void Llenar(int cantidadElementos, int min = 1, int max = 100000)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Random rnd = new Random();

            _inicio = null;
            _fin = null;
            _cantidad = 0;

            for (int i = 0; i < cantidadElementos; i++)
            {
                Agregar(rnd.Next(min, max + 1));
            }
            sw.Stop();
            Console.WriteLine($"\nSe generaron {cantidadElementos:N0} nodos.");
            MostrarTiempo(sw.Elapsed);
        }

    
        public override string ToString()
        {
            if (EstaVacia) return "La lista está vacía.";

            StringBuilder sb = new StringBuilder();
            Nodo actual = _inicio;
            int limiteVisual = 1000;
            int contador = 0;

            while (actual != null)
            {
                sb.Append(actual.Dato);
                if (actual.Siguiente != null) sb.Append(" -> ");

                actual = actual.Siguiente;
                contador++;

                if (contador >= limiteVisual && _cantidad > limiteVisual)
                {
                    sb.Append($" ... [y {_cantidad - limiteVisual:N0} nodos más]");
                    break;
                }
            }
            return sb.ToString();
        }

        
        public bool EsPar(int numero) => numero % 2 == 0;

      
        public bool EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            if (numero == 2) return true;
            if (numero % 2 == 0) return false;

            int limite = (int)Math.Sqrt(numero);
            for (int i = 3; i <= limite; i += 2)
            {
                if (numero % i == 0) return false;
            }
            return true;
        }

        
        public MiListaEnlazada ObtenerPares()
        {
            Stopwatch sw = Stopwatch.StartNew();
            MiListaEnlazada listaPares = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                {
                    listaPares.Agregar(actual.Dato);
                }
                actual = actual.Siguiente;
            }
            sw.Stop();
            Console.WriteLine($"\nPares encontrados: {listaPares.Cantidad:N0}");
            MostrarTiempo(sw.Elapsed);
            return listaPares;
        }

        
        public MiListaEnlazada ObtenerPrimos()
        {
            Stopwatch sw = Stopwatch.StartNew();
            MiListaEnlazada listaPrimos = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                {
                    listaPrimos.Agregar(actual.Dato);
                }
                actual = actual.Siguiente;
            }
            sw.Stop();
            Console.WriteLine($"\nPrimos encontrados: {listaPrimos.Cantidad:N0}");
            MostrarTiempo(sw.Elapsed);
            return listaPrimos;
        }
        public void BusquedaSecuencial(int valor)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Nodo actual = _inicio;
            int posicion = 0;
            bool encontrado = false;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    encontrado = true;
                    break;
                }
                actual = actual.Siguiente;
                posicion++;
            }
            sw.Stop();

            if (encontrado)
                Console.WriteLine($"\n[Búsqueda Secuencial] Valor {valor} encontrado en la posición: {posicion}");
            else
                Console.WriteLine($"\n[Búsqueda Secuencial] El valor {valor} no fue encontrado en la lista.");

            MostrarTiempo(sw.Elapsed);
        }

        public void BusquedaSecuencialMejorada(int valor)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Nodo actual = _inicio;
            int posicion = 0;
            int comparaciones = 0;
            bool encontrado = false;

            while (actual != null)
            {
                comparaciones++;
                if (actual.Dato == valor)
                {
                    encontrado = true;
                    break;
                }
                actual = actual.Siguiente;
                posicion++;
            }
            sw.Stop();

            if (encontrado)
                Console.WriteLine($"\n[Búsqueda Mejorada] Valor {valor} encontrado en posición: {posicion}");
            else
                Console.WriteLine($"\n[Búsqueda Mejorada] Valor {valor} no encontrado.");

            Console.WriteLine($"Comparaciones realizadas: {comparaciones:N0}");
            MostrarTiempo(sw.Elapsed);
        }

        public void BuscarTodos(int valor)
        {
            Stopwatch sw = Stopwatch.StartNew();
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo actual = _inicio;
            int index = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    posiciones.Agregar(index);
                }
                actual = actual.Siguiente;
                index++;
            }
            sw.Stop();

            if (posiciones.EstaVacia)
            {
                Console.WriteLine($"\nNo se encontraron apariciones del valor {valor}.");
            }
            else
            {
                Console.Write("\nPosiciones encontradas: ");
                Nodo posActual = posiciones._inicio;
                while (posActual != null)
                {
                    Console.Write(posActual.Dato + (posActual.Siguiente != null ? ", " : ""));
                    posActual = posActual.Siguiente;
                }
                Console.WriteLine($"\nTotal de apariciones: {posiciones.Cantidad:N0}");
            }
            MostrarTiempo(sw.Elapsed);
        }
        public void OrdenamientoBurbuja()
        {
            if (_cantidad < 2) return;

            Stopwatch sw = Stopwatch.StartNew();
            bool huboIntercambio;
            Nodo limite = null;

            do
            {
                huboIntercambio = false;
                Nodo actual = _inicio;

                while (actual.Siguiente != limite)
                {
                    if (actual.Dato > actual.Siguiente.Dato)
                    {
                        int temp = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = temp;
                        huboIntercambio = true;
                    }
                    actual = actual.Siguiente;
                }
                limite = actual;
            } while (huboIntercambio);

            sw.Stop();
            Console.WriteLine("\n[Ordenamiento Burbuja completado]");
            MostrarTiempo(sw.Elapsed);
        }

       
        public void OrdenamientoSeleccion()
        {
            if (_cantidad < 2) return;

            Stopwatch sw = Stopwatch.StartNew();
            Nodo actual = _inicio;

            while (actual != null)
            {
                Nodo minimo = actual;
                Nodo siguiente = actual.Siguiente;

                while (siguiente != null)
                {
                    if (siguiente.Dato < minimo.Dato)
                    {
                        minimo = siguiente;
                    }
                    siguiente = siguiente.Siguiente;
                }

                if (minimo != actual)
                {
                    int temp = actual.Dato;
                    actual.Dato = minimo.Dato;
                    minimo.Dato = temp;
                }
                actual = actual.Siguiente;
            }

            sw.Stop();
            Console.WriteLine("\n[Ordenamiento Selección completado]");
            MostrarTiempo(sw.Elapsed);
        }

      
        public void OrdenamientoInsercion()
        {
            if (_cantidad < 2) return;

            Stopwatch sw = Stopwatch.StartNew();
            Nodo ordenada = null;
            Nodo actual = _inicio;

            while (actual != null)
            {
                Nodo siguiente = actual.Siguiente;

                if (ordenada == null || ordenada.Dato >= actual.Dato)
                {
                    actual.Siguiente = ordenada;
                    ordenada = actual;
                }
                else
                {
                    Nodo temp = ordenada;
                    while (temp.Siguiente != null && temp.Siguiente.Dato < actual.Dato)
                    {
                        temp = temp.Siguiente;
                    }
                    actual.Siguiente = temp.Siguiente;
                    temp.Siguiente = actual;
                }
                actual = siguiente;
            }

            _inicio = ordenada;

            Nodo rastreador = _inicio;
            while (rastreador != null && rastreador.Siguiente != null)
            {
                rastreador = rastreador.Siguiente;
            }
            _fin = rastreador;

            sw.Stop();
            Console.WriteLine("\n[Ordenamiento Inserción completado]");
            MostrarTiempo(sw.Elapsed);
        }

        
        private void MostrarTiempo(TimeSpan ts)
        {
            long nanosegundosTotales = ts.Ticks * 100;
            Console.WriteLine($"Tiempo -> Minutos: {ts.Minutes} | Segundos: {ts.Seconds} | Milisegundos: {ts.Milliseconds} | Nanosegundos: {nanosegundosTotales:N0} ns");
        }
    }
}