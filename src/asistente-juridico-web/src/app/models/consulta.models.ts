export interface ConsultaRequest {
  caseText: string;
}

export interface CitationDto {
  law: string;
  article?: string;
  sourceName: string;
  url: string;
}

export interface ConsultaResponse {
  legalArea: string;
  keywords: string[];
  answer: string;
  citations: CitationDto[];
  insufficientEvidence: boolean;
  disclaimer: string;
}

export interface ChatMessage {
  role: 'user' | 'assistant';
  content: string;
  timestamp: Date;
  response?: ConsultaResponse;
}
