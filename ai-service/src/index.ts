import express from 'express';

const app = express();
app.use(express.json());

app.get('/health', (_req, res) => {
  res.json({ service: 'ai-service', status: 'ok' });
});

// Stub for Genkit flow — wire up @genkit-ai/* and Gemini provider here.
app.post('/generate', (req, res) => {
  res.json({ echo: req.body, note: 'Genkit flow not yet implemented' });
});

const port = Number(process.env.PORT ?? 3000);
app.listen(port, () => {
  console.log(`ai-service listening on ${port}`);
});
