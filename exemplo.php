<?php

// DTO de entrada
class AumentarKmRequestDTO {
    public string $placa;
    public int $kmASomar;

    public function __construct(string $placa, int $kmASomar) {
        $this->placa = $placa;
        $this->kmASomar = $kmASomar;
    }
}

// DTO de saída
class CarroResumoResponseDTO {
    public string $placa;
    public int $kmAtual;
    public string $modelo;

    public function __construct(string $placa, int $kmAtual, string $modelo) {
        $this->placa = $placa;
        $this->kmAtual = $kmAtual;
        $this->modelo = $modelo;
    }
}

// Entity
class Carro {
    private string $placa;
    private int $kmAtual;
    private string $modelo;

    private function __construct(string $placa, int $kmAtual, string $modelo) {
        // Validação de domínio
        if (!preg_match('/^[A-Z]{3}[0-9][A-Z][0-9]{2}$/', $placa)) {
            throw new Exception("Placa inválida");
        }
        if ($kmAtual < 0) {
            throw new Exception("KM não pode ser negativo");
        }
        $this->placa = $placa;
        $this->kmAtual = $kmAtual;
        $this->modelo = $modelo;
    }

    // Factory para criar a Entity a partir de dados do banco
    public static function fromArray(array $data): Carro {
        return new Carro($data['placa'], $data['km_atual'], $data['modelo']);
    }

    // Método de negócio
    public function aumentarKm(int $kmASomar) {
        if ($kmASomar <= 0) {
            throw new Exception("KM a somar deve ser positivo");
        }
        $this->kmAtual += $kmASomar;
    }

    // Para montar o DTO de saída
    public function toResumoDTO(): CarroResumoResponseDTO {
        return new CarroResumoResponseDTO($this->placa, $this->kmAtual, $this->modelo);
    }
}

// Repository (simulação)
class CarroRepository {
    // Simula um banco de dados
    private array $db = [
        'ABC1D23' => ['placa' => 'ABC1D23', 'km_atual' => 10000, 'modelo' => 'Gol'],
    ];

    public function buscarPorPlaca(string $placa): ?Carro {
        if (!isset($this->db[$placa])) {
            return null;
        }
        return Carro::fromArray($this->db[$placa]);
    }

    public function salvar(Carro $carro) {
        // Aqui salvaria no banco
        // Exemplo omitido
    }
}

// Application Service (caso de uso)
class CarroService {
    private CarroRepository $repo;

    public function __construct(CarroRepository $repo) {
        $this->repo = $repo;
    }

    public function aumentarKm(AumentarKmRequestDTO $dto): CarroResumoResponseDTO {
        // Validação básica do DTO
        if (empty($dto->placa)) {
            throw new Exception("Placa obrigatória");
        }
        if ($dto->kmASomar <= 0) {
            throw new Exception("KM deve ser positivo");
        }

        // Buscar o carro (Entity) pelo repositório
        $carro = $this->repo->buscarPorPlaca($dto->placa);
        if (!$carro) {
            throw new Exception("Carro não encontrado");
        }

        // Regras de negócio na Entity
        $carro->aumentarKm($dto->kmASomar);

        // Persistir alterações
        $this->repo->salvar($carro);

        // Retornar DTO de saída
        return $carro->toResumoDTO();
    }
}

// Controller (simulação)
function endpointAumentarKm(array $request) {
    $dto = new AumentarKmRequestDTO($request['placa'], $request['kmASomar']);
    $service = new CarroService(new CarroRepository());
    try {
        $resposta = $service->aumentarKm($dto);
        echo json_encode($resposta);
    } catch (Exception $e) {
        echo json_encode(['erro' => $e->getMessage()]);
    }
}

// Exemplo de chamada do endpoint
endpointAumentarKm(['placa' => 'ABC1D23', 'kmASomar' => 500]);
