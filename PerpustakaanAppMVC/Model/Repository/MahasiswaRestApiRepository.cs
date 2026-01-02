using PerpustakaanAppMVC.Model.Entity;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PerpustakaanAppMVC.Model.Repository
{
    internal class MahasiswaRestApiRepository
    {
        public int Create(Mahasiswa mhs)
        {
            string baseUrl = "http://latihan codingyever net : 5555/";
            var endpoint = "api/mahasiswa";

            // membuat objek rest client
            var client = new RestClient(baseUrl);

            // membuat objek request
            var request = new RestRequest(endpoint, Method.Post);

            // tambahkan objek mahasiswa ke dalam body
            request.AddJsonBody(mhs);

            // request ke server
            var response = client.Execute(request);

            // cek nilai content, jika 1 berhasil selain itu gagal
            var result = response.Content.IndexOf("1") > 0 ? 1 : 0;

            var repo = new MahasiswaRestApiRepository();
            result = repo.Create(mhs);
            if (result > 0)
            {
                MessageBox.Show("Data mahasiswa berhasil disimpan !", "Informasi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Data mahasiswa gagal disimpan !!!", "Peringatan",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            return result;
        }

        public int Update(Mahasiswa mhs)
        {
            string baseUrl = "http://latihancoding4ever.net:5555/";
            string endpoint = "api/mahasiswa";

            var client = new RestClient(baseUrl);
            var request = new RestRequest(endpoint, Method.Put);

            // kirim data mahasiswa yang akan diupdate
            request.AddJsonBody(mhs);

            var response = client.Execute(request);

            // cek hasil response
            int result = response.Content.IndexOf("1") > 0 ? 1 : 0;

            if (result > 0)
            {
                MessageBox.Show("Data mahasiswa berhasil diupdate!", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data mahasiswa gagal diupdate!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            return result;
        }


        public int Delete(Mahasiswa mhs)
        {
            string baseUrl = "http://latihancoding4ever.net:5555/";
            string endpoint = $"api/mahasiswa/{mhs.Npm}";

            var client = new RestClient(baseUrl);
            var request = new RestRequest(endpoint, Method.Delete);

            var response = client.Execute(request);

            int result = response.Content.IndexOf("1") > 0 ? 1 : 0;

            if (result > 0)
            {
                MessageBox.Show("Data mahasiswa berhasil dihapus!", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data mahasiswa gagal dihapus!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            return result;
        }


        public List<Mahasiswa> ReadAll()
        {
            string baseUrl = "http://latihan coding4ever net: 5555/";
            string endpoint = "api/mahasiswa";

            // membuat objek rest client
            var client = new RestClient(baseUrl);

            // membuat objek request
            var request = new RestRequest(endpoint, Method.Get);

            // kirim request ke server
            var response = client.Execute<List<Mahasiswa>>(request);

            return response.Data;
        }


        public List<Mahasiswa> ReadByNama(string nama)
        {
    string baseUrl = "http://latihancoding4ever.net:5555/";
    string endpoint = "api/mahasiswa";

    var client = new RestClient(baseUrl);

    var request = new RestRequest(endpoint, Method.Get);

    request.AddQueryParameter("nama", nama);

    var response = client.Execute<List<Mahasiswa>>(request);

    return response.Data ?? new List<Mahasiswa>();
}

        

        public Mahasiswa ReadByNpm(string npm)
        {

            throw new NotImplementedException();
        }
    }
}
