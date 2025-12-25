# Local Testing Instructions

Local testing setup is an HTTP app running behind an HTTPS load balancer.

1. Follow the initial instructions in [Auth0 Documentation](https://auth0.com/blog/securing-razor-pages-applications-with-auth0/) to create a test application.

2. Set the domain and client ID as environment variables:

    ```
    export TEST_APP_AUTH0_DOMAIN=<DOMAIN-HERE>
    export TEST_APP_AUTH0_CLIENT_ID=<CLIENT-ID-HERE>
    ```

3. Create a self-signed SSL certificate using the `make-localhost-certificate.sh` script:

    ```bash
    ./make-localhost-certificate.sh
    ```

4. Bring up the HTTPS wrapper (uses HAProxy):

    ```bash
    docker compose up -d https
    ```

5. Bring up the `app` container, which holds the main app.

    ```bash
    docker compose up app
    ```

6. Visit the home page at https://localhost:8443/