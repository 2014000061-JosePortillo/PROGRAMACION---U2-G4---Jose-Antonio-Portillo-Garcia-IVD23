Algoritmo Act3_Lecc10_inciso1
	Definir num, suma, div, i Como Entero
	Escribir "===NUMEROS PRIMOS: SUMA==="
	Para num=1 Hasta 22 Hacer
		div=0
		Para i=1 Hasta num Hacer
			Si num mod i == 0 Entonces
				div = div +1
			Fin Si
		Fin Para
		Si div = 2 Entonces
			suma = suma + num
		Fin Si
	Fin Para
	Escribir "La suma total de los números primos entre 1 y 22 es: ", suma
FinAlgoritmo
