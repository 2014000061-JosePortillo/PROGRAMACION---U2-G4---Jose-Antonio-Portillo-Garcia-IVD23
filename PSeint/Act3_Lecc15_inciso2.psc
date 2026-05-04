Algoritmo Act3_Lecc15_inciso2
	Definir num, suma, div, i, cant Como Entero
	Escribir "===NUMEROS PRIMOS ENTRE 300 al 1==="
	suma = 0
	cant = 0
	Para num=300 Hasta 1 Con Paso -1 Hacer
		div = 0
		Para i = 1 Hasta num Hacer
			Si num mod i = 0 Entonces
				div = div + 1 
			Fin Si
		Fin Para
		Si div = 2 Entonces
			cant = cant + 1
		Fin Si
		Si num mod 2 = 0 Entonces
			suma = suma + num
		Fin Si
	Fin Para
	Escribir "Hay ",cant, " numeros primos en total"
	Escribir "La suma total de los numeros pares es: ", suma
FinAlgoritmo
