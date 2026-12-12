export interface InternalSuccessResponse<T> {
  success: true;
  message: string;
  data: T;
}

export interface InternalErrorResponse {
  success: false;
  message: string;
  errors?: string[];
}

export type InternalApiResponse<T> = InternalSuccessResponse<T> | InternalErrorResponse;

