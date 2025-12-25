#!/bin/bash

cd "$(readlink -f "$(dirname "${0}")")"

openssl req -x509 -out haproxy-config/certs/localhost.crt -keyout haproxy-config/certs/localhost.crt.key \
  -newkey rsa:2048 -nodes -sha256 \
  -subj '/CN=localhost' -extensions EXT -config <( \
  printf "[dn]\\nCN=localhost\\n[req]\\ndistinguished_name = dn\\n[EXT]\\nsubjectAltName=DNS:localhost\\nkeyUsage=digitalSignature\\nextendedKeyUsage=serverAuth")

  chmod o+r haproxy-config/certs/*