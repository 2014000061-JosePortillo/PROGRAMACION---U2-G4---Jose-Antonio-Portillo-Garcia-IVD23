Algoritmo Act1_Lecc9_inciso1
	Definir num, cant, m Como Entero
	Escribir "===BASCULA==="
	Mientras m < 1000 Hacer
		Escribir Sin Saltar "Cantidad de manzanas que desea adquirir:"
		Leer cant
		num = 180
		m = num * cant
		Escribir "Tienes ", m, " gramos en manzanas"
		Si m >= 1000 Entonces
			Escribir "Ha llegado al kilo de manzanas"
		SiNo
			Escribir "Falta para llegar al kilo de manzanas"
		Fin Si
	Fin Mientras
FinAlgoritmo
