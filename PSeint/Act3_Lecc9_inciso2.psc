Algoritmo Act3_Lecc9_inciso2
	Definir num, i, c Como Entero
	Escribir "===NUMEROS PRIMOS==="
	Escribir Sin Saltar "Escriba un numero a evaluar:"
	Leer num
	i= 1
	c= 1
	Mientras i <= num Hacer
		Si num mod i = 0 Entonces
			c = c + 1
		Fin Si
		i = i + 1
	Fin Mientras
	Si c = 2 Entonces
		Escribir "El numero no es primo"
	SiNo
		Escribir "El numero es primo"
	Fin Si
FinAlgoritmo
