# 📸 Image Recognition API - Amazon Rekognition com .NET

API REST para reconhecimento de imagens usando Amazon Rekognition e SkiaSharp.

---

## 🎯 Objetivo

Explorar as capacidades de IA/ML do Amazon Rekognition para análise de imagens sem precisar treinar modelos.

---

## 🏗️ Arquitetura

```
ASP.NET Core Minimal API
    ├── POST /images/labels → Detecta objetos/animais/pessoas
    ├── POST /images/moderate → Verifica conteúdo inapropriado
    ├── POST /images/analyze-face → Analisa idade, emoções, gênero
    └── POST /images/blur-faces → Desfoca rostos (privacidade)
```

**Serviços AWS:**
- **Amazon Rekognition** - IA para análise de imagens

**Bibliotecas:**
- **SkiaSharp** - Processamento de imagens (blur)

---

## 🚀 Deploy

### 1. Instalar dependências

```bash
dotnet restore
```

### 2. Configurar AWS CLI

```bash
aws configure
# Insira suas credenciais AWS
```

### 3. Rodar localmente

```bash
dotnet run
```

Acesse: `http://localhost:5xxx/swagger`

---

## 🧪 Testes

### 1. Detectar Labels

```bash
curl -X POST http://localhost:5xxx/images/labels \
  -F "file=@foto.jpg"
```

**Resposta:**
```json
[
  { "name": "Animal", "confidence": 91.41 },
  { "name": "Dog", "confidence": 91.22 },
  { "name": "Pet", "confidence": 91.22 }
]
```

### 2. Moderar Conteúdo

```bash
curl -X POST http://localhost:5xxx/images/moderate \
  -F "file=@foto.jpg"
```

**Resposta (segura):**
```json
{ "status": "safe" }
```

**Resposta (inapropriada):**
```json
{
  "status": "unsafe",
  "labels": [
    { "name": "Suggestive", "confidence": 96.5 }
  ]
}
```

### 3. Analisar Rosto

```bash
curl -X POST http://localhost:5xxx/images/analyze-face \
  -F "file=@rosto.jpg"
```

**Resposta:**
```json
[
  {
    "ageRange": "23-29",
    "gender": { "value": "Male" },
    "emotions": ["HAPPY", "CALM", "SURPRISED"],
    "smile": true,
    "eyeglasses": false,
    "beard": false,
    "confidence": 99.99
  }
]
```

### 4. Desfocar Rostos

```bash
curl -X POST http://localhost:5xxx/images/blur-faces \
  -F "file=@rosto.jpg" \
  --output blurred.jpg
```

Retorna a imagem com rostos desfocados.

---

## 🔑 Pontos-Chave

### Amazon Rekognition
- **DetectLabels** - Identifica objetos, cenas, atividades
- **DetectModerationLabels** - Detecta conteúdo inapropriado
- **DetectFaces** - Analisa atributos faciais (idade, emoções, gênero)
- **MinConfidence** - Filtro de confiança mínima (90%)

### SkiaSharp
- **SKBitmap.Decode** - Carrega imagem
- **SKCanvas** - Desenha sobre a imagem
- **SKImageFilter.CreateBlur** - Aplica blur em regiões específicas
- **BoundingBox** - Coordenadas dos rostos detectados

### Casos de Uso
- Moderação automática de conteúdo em redes sociais
- Proteção de privacidade (blur de rostos)
- Catalogação automática de imagens
- Análise de sentimento em fotos
- Busca visual de produtos

---

## 📊 Custos AWS

- **Rekognition:** 5.000 imagens/mês grátis (primeiros 12 meses)
- Depois: $1.00 por 1.000 imagens analisadas

---

## 🛠️ Tecnologias

- **.NET 10** - Runtime
- **ASP.NET Core Minimal API** - Framework web
- **AWSSDK.Rekognition** - Cliente AWS
- **SkiaSharp** - Processamento de imagens
- **Swashbuckle** - Documentação Swagger

