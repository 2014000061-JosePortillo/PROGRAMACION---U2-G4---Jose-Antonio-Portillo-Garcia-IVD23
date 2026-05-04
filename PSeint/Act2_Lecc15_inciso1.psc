Algoritmo Act2_Lecc15_inciso1
	Definir num, suma, div, i, cant Como Entero
	Escribir "===NUMEROS PRIMOS ENTRE EL 1 AL 100==="
	suma = 0
	cant = 0
	Para num=1 Hasta 100 Hacer
		div=0
		Para i=1 Hasta num Hacer
			Si num mod i == 0 Entonces
				div = div +1
			Fin Si
		Fin Para
		Si div = 2 Entonces
			suma = suma + num
			cant = cant + 1
		Fin Si
	Fin Para
	Escribir "Hay ",cant, " numeros primos en total"
	Escribir "La suma total de los números primos entre los numeros es: ", suma
FinAlgoritmo
