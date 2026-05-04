Algoritmo Act3_Lecc11_inciso1
	Definir num, num2, suma, div, i Como Entero
	Escribir "===NUMEROS PRIMOS: SUMA==="
	Escribir "Escriba 2 numeros: 	"
	Leer num, num2
	Para num=num Hasta num2 Hacer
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
	Escribir "La suma total de los números primos entre los numeros es: ", suma
FinAlgoritmo