USE Paradigma;

SELECT 
    d.Nome AS Departamento,
    p.Nome AS Pessoa,
    p.Salario
FROM Pessoa p
INNER JOIN (
    SELECT DeptId, MAX(Salario) AS MaxSalario
    FROM Pessoa
    GROUP BY DeptId
) m ON p.DeptId = m.DeptId 
   AND p.Salario = m.MaxSalario
INNER JOIN Departamento d ON d.Id = p.DeptId
ORDER BY d.Nome;