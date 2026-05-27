#include <iostream>
using namespace std;
#include <vector> 
#include <random>

vector<int> diasPorMes = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

	struct fecha {
		int d,m,a;
	};
	
	struct TDAPersona {
		int codigo;
		string nombre;
		string apellido;
		string ciudad;
		string correo;
		string telefono;
		fecha feNacimiento;	
	};
	
	struct nodo {
		TDAPersona info;
		nodo *sig;
	};

bool validarFecha(int d, int m, int a) {
    if (m == 2 and ((a % 4 == 0 and a % 100 != 0) or (a % 400 == 0))) {
        diasPorMes[m-1]++;
    };

    if (d > diasPorMes[m-1] or d < 1 or m > 12 or m < 1 or a < 1900) {
        return false;
    }
    return true;
};
	
int numeroAleatorio(int min, int max) {
    random_device rd;
    mt19937 gen(rd()); // Generador de Números Aleatorios
    uniform_int_distribution<> distrib(min, max); //Distribución de números.
    return distrib(gen); //Genera el valor
}

fecha generarFechaNacimiento() {
	fecha feNueva;
    feNueva.a = numeroAleatorio(1900, 2010);  
    feNueva.m = numeroAleatorio(1, 12);

    switch (feNueva.m) {
        case 2: // febrero
            feNueva.d = (feNueva.m % 4 == 0 && (feNueva.m % 100 != 0 || feNueva.m % 400 == 0)) ? 29 : 28;
            break;
        case 4: case 6: case 9: case 11:
            feNueva.d = 30;
            break;
        default:
            feNueva.d = 31;
    }

    feNueva.d = numeroAleatorio(1, feNueva.d);
    return feNueva;
}


bool esCorreoValido(string correo) {
    
    size_t posArroba = correo.find('@');
    //Tipo: size_t (entero sin signo).
	//Valor: el valor máximo que puede tomar un size_t (generalmente -1 convertido a size_t).
	//Significado: "no encontrado" en operaciones como .find(), .rfind(), .find_first_of(), etc.
    if (posArroba == string::npos || posArroba == 0) {
    	//En C++, std::string::npos es una constante estática usada para indicar 
		//que no se encontró una coincidencia en funciones de búsqueda de std::string.
        return false; 
    }
    size_t posPunto = correo.find('.', posArroba);
    if (posPunto == string::npos || posPunto == posArroba + 1) {
        return false; 
    }

    if (posPunto == correo.size() - 1) {
        return false;
    }

    if (correo.find(' ') != std::string::npos) {
        return false;
    }

    if (correo.find('@', posArroba + 1) != std::string::npos) {
        return false;
    }

    return true;
}
bool probarRetricciones(TDAPersona per){
	
	
	return per.telefono.length()==10 
			and validarFecha(per.feNacimiento.d,per.feNacimiento.m,per.feNacimiento.a)
			and esCorreoValido(per.correo);
}

nodo *crearNodo(int cod, string nombre)
{
	nodo* nuevo = new nodo;
    nuevo->info.codigo = cod;
    nuevo->info.nombre = nombre;
    nuevo->sig = nullptr;
    return nuevo;
}

nodo *crearNodoAleatorio()
{
	vector<string> nombres = {"Ana", "Luis", "Carlos", "María", "Elena", "Jorge", "Camila", "Pedro", "Valentina", "Andrés"};
    vector<string> apellidos = {"Gómez", "Rodríguez", "Martínez", "López", "Hernández", "Pérez", "Ramírez", "Sánchez", "Torres", "Cruz"};
	nodo* nuevo = new nodo;
    nuevo->info.codigo= numeroAleatorio(100000, 999999);;
    nuevo->info.nombre = nombres[numeroAleatorio(0, nombres.size() - 1)];
    nuevo->info.apellido = apellidos[numeroAleatorio(0, apellidos.size() - 1)];
    /*hacer Ciudad Aleatoria
    nuevo->info.ciudad;
    hacer telefono Aleatoria
    nuevo->info.telefono =*/
    nuevo->info.correo = nuevo->info.nombre + nuevo->info.apellido+"@ejemplo.com";
    nuevo->info.feNacimiento = generarFechaNacimiento();
    nuevo->sig = nullptr;
    return nuevo;
}

nodo *crearNodo()
{
	nodo* nuevo = new nodo;
    cout << "Ingrese codigo: ";
    cin >> nuevo->info.codigo;
    cout << "Ingrese nombre: ";
    cin >> nuevo->info.nombre;
    cout << "Ingrese apellido: ";
    cin >> nuevo->info.apellido;
    cout << "Ingrese ciudad: ";
    cin >> nuevo->info.ciudad;
    cout << "Ingrese telefono: ";
    cin >> nuevo->info.telefono;
    cout << "Ingrese correo: ";
    cin >> nuevo->info.correo;
    cout << "Ingrese fecha de nacimiento (dia mes anio): ";
    cin >> nuevo->info.feNacimiento.d >> nuevo->info.feNacimiento.m >> nuevo->info.feNacimiento.a;
    nuevo->sig = nullptr;
    
    if (probarRetricciones (nuevo->info))
        return nuevo;
    else
    	return crearNodo();
}

void imprimir(nodo* aux) {
    if (aux != NULL) {
        cout << "\n--- Datos de la persona ---\n";
        cout << "Código: " << aux->info.codigo << endl;
        cout << "Nombre: " << aux->info.nombre << " " << aux->info.apellido << endl;
        cout << "Ciudad: " << aux->info.ciudad << endl;
        cout << "Correo: " << aux->info.correo << endl;
        cout << "Teléfono: " << aux->info.telefono << endl;
        cout << "Fecha de nacimiento: " << aux->info.feNacimiento.d << "/"
             << aux->info.feNacimiento.m << "/"
             << aux->info.feNacimiento.a << endl;
    } else {
        cout << "Nodo vacío." << endl;
    }
}

void modificarFecha(nodo *aux) {
    if (!aux) return;

    int newD, newM, newA;
    do {
        cout << "Ingrese nueva fecha de nacimiento (DD MM AAAA): ";
        cin >> newD >> newM >> newA;
    } while (!validarFecha(newD, newM, newA));
    aux->info.feNacimiento.a = newA;
    aux->info.feNacimiento.m = newM;
    aux->info.feNacimiento.d = newD;

    cout << "Se actualizó la fecha correctamente. " << endl;
};
