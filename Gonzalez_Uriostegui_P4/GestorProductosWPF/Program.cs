

//MOSTRAR ELEMENTOS EN LISTAS 

/*{
    foreach (Producto producto in productos)
    {
        Console.WriteLine(producto.ToString()); 
    }
} */



public class Producto
{
    public int Id { get; set; }
    public string CodigoBarras { get; set; }
    public string Nombre { get; set; }
    public string Categoria { get; set; }
    public double Precio { get; set; }
    public int Stock { get; set; }

    public override string  ToString()
    {
        return $"{Id} | {CodigoBarras} | {Nombre} | {Categoria} | {Precio} | Stock: {Stock}";
    }
}

public class GestorProductos
{
    //Lista Gestor 

    private List<Producto> listaProductos = new List<Producto>();   

    //Diccionario 

    private Dictionary<string,Producto> diccionarioPorCodigo = new Dictionary<string,Producto>();

    //OPERACIONES CON LISTA

    public void AgregarProductos(Producto p)
    { 
        //Validar codigo de barras 
        if (diccionarioPorCodigo.ContainsKey(p.CodigoBarras))
        {
            throw new Exception("El código de barras ya existe");
        }
        listaProductos.Add(p);
        diccionarioPorCodigo[p.CodigoBarras] = p;
    }
    public List<Producto> ObtenerListaProductos()
    {
        return new List<Producto>(listaProductos);
    }

    public bool EliminarProductos(string codigoBarras)
    {
        if (diccionarioPorCodigo.TryGetValue(codigoBarras, out var producto))
        {
            listaProductos.Remove(producto);
            diccionarioPorCodigo.Remove(codigoBarras);
            return true;
        }
        return false;   
    }

    public void MostrarInventario()
    {
        Console.WriteLine("Inventario por orden de ingreso");

            foreach(Producto producto in listaProductos)
        {
            Console.WriteLine(producto.ToString);
        }
    }

    //Operacines con dicc

    public Producto BuscarPorCodigo(string codigoBarras)
    {
        return diccionarioPorCodigo.TryGetValue(codigoBarras, out var producto) ? producto : null;
    }

    public bool ExisteProducto(string codigoBarras)
    {
        return diccionarioPorCodigo.ContainsKey(codigoBarras);
    }
    
    public void MostrarProductosPorCategoria(string categoria)
    {
        foreach(Producto producto in diccionarioPorCodigo.Values)
        {
            if(producto.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(producto.ToString);
            }
        }
    }
}

//Actividad 2 

public class Ordenador
{
    //QuickSort
    public static void QuickSortPorId(List<Producto> productos)
    {
        //Caso donde termina la recursividad
        if (productos.Count <= 1)
        {
            return;
        }

        //Seleccionar piote 

        Producto pivote = productos[productos.Count - 1];
        var menores = new List<Producto>();
        var mayores = new List<Producto>();

        //Reoganizar la lista para determinar menores o mayores al pivote 
        for (int i = 0; i < productos.Count; i++)
        {
            if (productos[i].Id < pivote.Id)
            {
                menores.Add(productos[i++]);
            }
            else
            {
                mayores.Add(productos[i++]);
            }
        }

        //Recursividad hasta llenar la lista 

        QuickSortPorId(menores);
        QuickSortPorId(mayores);


        //Reconstruir la lista con elementos ordenados
        productos.Clear();
        productos.AddRange(menores);
        productos.Add(pivote);
        productos.AddRange(mayores);
    }

    public static void QuickSortPorPrecio(List<Producto> productos)
    {
        //Caso donde termina la recursividad
        if (productos.Count <= 1)
        {
            return;
        }

        //Seleccionar piote 

        Producto pivote = productos[productos.Count - 1];
        var menores = new List<Producto>();
        var mayores = new List<Producto>();

        //Reoganizar la lista para determinar menores o mayores al pivote 
        for (int i = 0; i < productos.Count; i++)
        {
            if (productos[i].Precio < pivote.Id)
            {
                menores.Add(productos[i++]);
            }
            else
            {
                mayores.Add(productos[i++]);
            }
        }

        //Recursividad hasta llenar la lista 

        QuickSortPorPrecio(menores);
        QuickSortPorPrecio(mayores);


        //Reconstruir la lista con elementos ordenados
        productos.Clear();
        productos.AddRange(menores);
        productos.Add(pivote);
        productos.AddRange(mayores);
    }
    //MergeSort

    public static List<Producto> MergeSortPorNombre(List<Producto> productos)
    {
        if (productos.Count <= 1)
        {
            return productos;
        }

        //Dividir la lista en dos partes 
        int mitad = productos.Count / 2;

        var izquierda = productos.GetRange(0, mitad);
        var derecha = productos.GetRange(mitad, productos.Count - mitad);

        //Ordenar recursivamente cada mitad 

        izquierda = MergeSortPorNombre(izquierda);
        derecha = MergeSortPorNombre(derecha);

        //Mezclar las dos mitades 

        return Mezclar(izquierda, derecha);
    }

    private static List<Producto> Mezclar(List<Producto> izquierda, List<Producto> derecha)
    {
        var resultado = new List<Producto>();
        int i = 0; int j = 0;

        //Comparar y agregar en orden 

        while (i < izquierda.Count && j < derecha.Count)
        {
            if (string.Compare(izquierda[i].Nombre, derecha[j].Nombre) < 0)
            {
                resultado.Add(izquierda[i++]);
            }
            else
            {
                resultado.Add(derecha[j++]);
            }
        }
        while (i < izquierda.Count)
        {
            resultado.Add(izquierda[i++]);
        }
        while (j < derecha.Count)
        {
            resultado.Add((derecha[j++]));
        }
        return resultado;
    }

    public static List<Producto> MergeSortPorPrecio(List<Producto> productos)
    {
        if (productos.Count <= 1)
        {
            return productos;
        }

        //Dividir la lista en dos partes 
        int mitad = productos.Count / 2;

        var izquierda = productos.GetRange(0, mitad);
        var derecha = productos.GetRange(mitad, productos.Count - mitad);

        //Ordenar recursivamente cada mitad 

        izquierda = MergeSortPorPrecio(izquierda);
        derecha = MergeSortPorPrecio(derecha);

        //Mezclar las dos mitades 

        return MezclarPrecios(izquierda, derecha);
    }

    private static List<Producto> MezclarPrecios(List<Producto> izquierda, List<Producto> derecha)
    {
        var resultado = new List<Producto>();
        int i = 0;
        int j = 0;

        // Comparar y agregar en orden por precio
        while (i < izquierda.Count && j < derecha.Count)
        {
            if (izquierda[i].Precio < derecha[j].Precio)
            {
                resultado.Add(izquierda[i++]);
            }
            else
            {
                resultado.Add(derecha[j++]);
            }
        }

        while (i < izquierda.Count)
        {
            resultado.Add(izquierda[i++]);
        }

        while (j < derecha.Count)
        {
            resultado.Add(derecha[j++]);
        }

        return resultado;
    }
}


//Actividad 3 

public class Buscador
{
    //Busqueda Binaria (con una lista ordenada por id)
    public static (Producto, int) BusquedaBinaria(List<Producto> productos, int idBuscado)
    {
        int inicio = 0;
        int fin = productos.Count - 1;
        int iteraciones = 0;

        while (inicio >= fin)
        {
            iteraciones++;

            //Calcular el punto medio

            int medio = (inicio + fin) / 2; 

            //Comprobar si encontramos el Id

            if (productos[medio].Id == idBuscado)
            {
                return (productos[medio], iteraciones);
            }

            //Ajustar los limites de busqueda 

            if (productos[medio].Id < idBuscado)
            {
                inicio = medio + 1;//Buscando en la mitad derecha 
            }
            else
            {
                fin = medio - 1; //Buscando en la mitad izquierda 
            }
        }
        return (null, iteraciones); //No encontrado
    }

    //Busqueda secuencial

    public static (Producto, int) BusquedaSecuencial(List<Producto> productos,string nombreBuscado)
    {
        int iteraciones = 0;

        //Recorrer la lista elemento a elemento 

        foreach (Producto producto in productos)
        {
            iteraciones++;

            //Comparara el nombre con el buscado
            if (producto.Nombre.Equals(nombreBuscado, StringComparison.OrdinalIgnoreCase))
            {
                return (producto, iteraciones);
            }
        }

        return (null, iteraciones); //No encontrado 
    }
}