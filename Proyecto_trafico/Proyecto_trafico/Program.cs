//Escriba un programa que lea un conjunto de n números reales y calcule su media
//aritmética y su desviación estándar.
//Almacene los datos en una lista enlazada (implementada por usted o la de la
//biblioteca estándar, según indique el instructor). Esta estructura se reutilizará en los
//programas siguientes.
//Los datos pueden leerse de un archivo o del teclado; n no se conoce de antemano.
//Pruebe el programa con los dos conjuntos de datos de la tabla 6.1 y compare con los
//resultados esperados.
//Siga el guion PSP0 y entregue el código, el Resumen del Plan, el registro de tiempo, el
//registro de defectos y los resultados de prueba.

//Fórmulas
//Media: x̄ = (Σ xᵢ ) / n
//Varianza(muestral): σ² = Σ (xᵢ − x̄)² / (n − 1)
//Desviación estándar: σ = √σ²

using System;
using System.Collections.Generic;
using System.IO;

class Nodo
{
    public double Valor;
    public Nodo Siguiente;

    public Nodo(double valor)
    {
        Valor = valor;
        Siguiente = null;
    }
}

class ListaEnlazada
{
    private Nodo cabeza;

    public void Agregar(double valor)
    {
        Nodo nuevoNodo = new Nodo(valor);
        if (cabeza == null)
        {
            cabeza = nuevoNodo;
        }
        else
        {
            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevoNodo;
        }
    }

    public List<double> ObtenerValores()
    {
        List<double> valores = new List<double>();
        Nodo actual = cabeza;
        while (actual != null)
        {
            valores.Add(actual.Valor);
            actual = actual.Siguiente;
        }
        return valores;
    }
}

class Programa
{
    static void Main(string[] args)
    {
        ListaEnlazada lista = new ListaEnlazada();
        Console.WriteLine("Ingrese los números reales (escriba 'fin' para terminar):");

        string entrada;
        while ((entrada = Console.ReadLine()) != "fin")
        {
            if (double.TryParse(entrada, out double numero))
            {
                lista.Agregar(numero);
            }
            else
            {
                Console.WriteLine("Entrada no válida. Intente de nuevo.");
            }
        }

        List<double> valores = lista.ObtenerValores();
        double media = CalcularMedia(valores);
        double desviacionEstandar = CalcularDesviacionEstandar(valores, media);

        Console.WriteLine($"Media: {media}");
        Console.WriteLine($"Desviación Estándar: {desviacionEstandar}");
    }

    static double CalcularMedia(List<double> valores)
    {
        double suma = 0;
        foreach (double valor in valores)
        {
            suma += valor;
        }
        return suma / valores.Count;
    }

    static double CalcularDesviacionEstandar(List<double> valores, double media)
    {
        double sumaCuadrados = 0;
        foreach (double valor in valores)
        {
            sumaCuadrados += Math.Pow(valor - media, 2);
        }
        return Math.Sqrt(sumaCuadrados / (valores.Count - 1));
    }
}
