# Deployment Guide for OrchardCoreCMS-rgc.Web

## Required Environment Variables
- ASPNETCORE_URLS
- ASPIRE_DASHBOARD_OTLP_ENDPOINT_URL
- ASPIRE_DASHBOARD_OTLP_HTTP_ENDPOINT_URL
- ASPNETCORE_ENVIRONMENT=Production
- (Add any other secrets: DB connection string, SMTP, etc.)

## Steps for GitHub Actions Deployment
1. Add secrets in GitHub repository settings under Actions > Secrets and variables.
2. Reference secrets in your workflow YAML as environment variables.
3. Build and deploy using GitHub Actions.

## Steps for Contabo/Render Deployment
1. Set environment variables in the hosting platform's dashboard or via SSH.
2. Use Docker if desired, passing secrets at runtime (not in Dockerfile).
3. Ensure `appsettings.Production.json` is present and configured.
4. Start the application.

## Security Tips
- Never commit secrets to source code or config files.
- Rotate secrets regularly.
- Restrict access to environment variables.

## Example Docker Run Command
```
docker run -e ASPNETCORE_URLS="http://*:80" -e ASPIRE_DASHBOARD_OTLP_ENDPOINT_URL="http://your-otlp-endpoint:4317" -e ASPIRE_DASHBOARD_OTLP_HTTP_ENDPOINT_URL="http://your-otlp-endpoint:4318" -e ASPNETCORE_ENVIRONMENT="Production" orchardcorecms-rgc.web
```
